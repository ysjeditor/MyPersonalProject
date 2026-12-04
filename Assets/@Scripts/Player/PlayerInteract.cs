using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    PlayerController playerController = null;
    public IReaction reactionObject = null;
    Vector3 interactRaySetting = Vector3.zero;
    public Vector3 targetTransform = Vector3.zero;
    public bool targeted = false;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        Debug.DrawRay(playerController.transform.position + Vector3.down * 0.5f, Vector3.forward * 5f, Color.yellow);
    }

    public void Interacting()
    {
        Debug.Log("interacting 함수는 실행된 상태");
        interactRaySetting = playerController.transform.position + Vector3.down * 0.5f;

        if (Physics.Raycast(interactRaySetting, Vector3.forward * 5f, out RaycastHit target))
        {
            reactionObject = target.transform.gameObject.GetComponent<IReaction>();
            if (reactionObject != null)
            {
                Debug.Log("reactionObject가 null이 아님");
                targetTransform = target.transform.position;
                targeted = true;
            }
        }
        else
        {
            Debug.Log("reactionObject가 null임");
            targeted = false;
        }
    }

    public Vector3 GetTargetTransform()
    {
        return targetTransform;
    }

    public IReaction GetIReaction()
    {
        return reactionObject;
    }
}
