using System.Collections;
using TMPro;
using UnityEngine;
using PrimeTween;

// rotate with dot tween

public class SpaceStation : MonoBehaviour
{
    //[Header("Save")]
    // pos, flag
    //[SerializeField] private  

    // max fuel
    [Header("Fuel")]
    [SerializeField] private float fuelAmount = 100f;
    [SerializeField] private float fuelDuration = 3f;

    [Header("Entrance")]
    [SerializeField] private float entranceSpeedLimit = 0.1f; // 0.07 ~ 0.15
    public float GetEntranceSpeedLimit() => entranceSpeedLimit;

    [SerializeField] private GameObject entranceSpeedLimitText;

    //
    [Header("Station Movement")]
    
    [SerializeField] private bool rotatingStation = true;
    [Range(500f,50f)]
    [SerializeField] private float rotateDuration = 100f;
    //
    [Header("Col Arrays")]
    [SerializeField] private Collider2D[] colArray;

    //
    
    private Tween rotatingTween;

    // gap between player and station before it turns solid again after docking
    private const float restoreCollisionClearance = 0.5f;
    private Coroutine restoreCollisionRoutine;

    void Start()
    {
        entranceSpeedLimitText.GetComponent<TextMeshPro>().text = (entranceSpeedLimit * 10f).ToString();

        if(rotatingStation)
            TweeningRotation();
    }

    private void TweeningRotation()
    {
        // Rotate 'transform' around the z-axis by 360 degrees in 1 second 
        // start from the angle set in the editor
        Vector3 startAngles = this.transform.eulerAngles;

        rotatingTween = Tween.EulerAngles(this.transform, 
            startValue: startAngles, endValue: startAngles + new Vector3(0,0,360), duration: rotateDuration, 
            ease: Ease.Linear, cycles: -1);
    }

    //

    public void DockingSuccess()
    {
        Debug.Log("Docking Success");
        // effect

        // let the player pass through the station while docked
        SetPlayerCollisionIgnored(true);

        //
        Player.Instance.SetParentObject(this.transform);
        Player.Instance.InactivePlayerController();

        //

        // fueliing (max fuel)
        Player.Instance.FuelFromSpaceStation();
        // 

        // stop rotating after fueling
        //rotatingTween.Stop();

        Invoke("Complete", fuelDuration);

        //StartCoroutine();
    }

    private void Complete()
    {
        rotatingTween.Stop();
        Player.Instance.ReleaseParentObject();
        Player.Instance.ActivePlayerController();

        if (restoreCollisionRoutine != null)
            StopCoroutine(restoreCollisionRoutine);

        restoreCollisionRoutine = StartCoroutine(RestoreCollisionWhenPlayerClear());
    }

    private void SetPlayerCollisionIgnored(bool ignore)
    {
        if (Player.Instance == null) return;

        Collider2D playerCol = Player.Instance.GetComponent<Collider2D>();
        if (playerCol == null) return;

        foreach (Collider2D col in colArray)
        {
            if (col != null)
                Physics2D.IgnoreCollision(playerCol, col, ignore);
        }
    }

    // the station becomes solid again only after the player has moved clear of it,
    // otherwise re-enabling would crash a rocket that is still touching the arm
    private IEnumerator RestoreCollisionWhenPlayerClear()
    {
        var wait = new WaitForFixedUpdate();

        while (!IsPlayerClear())
            yield return wait;

        SetPlayerCollisionIgnored(false);
        restoreCollisionRoutine = null;
    }

    private bool IsPlayerClear()
    {
        if (Player.Instance == null) return false;

        Collider2D playerCol = Player.Instance.GetComponent<Collider2D>();
        if (playerCol == null || !playerCol.isActiveAndEnabled) return false;

        foreach (Collider2D col in colArray)
        {
            if (col == null) continue;

            ColliderDistance2D d = playerCol.Distance(col);
            if (!d.isValid || d.distance < restoreCollisionClearance)
                return false;
        }

        return true;
    }



    public void DockingFailure()
    {
        Debug.Log("!!! DockingFailure");
        // effect
    }




}
