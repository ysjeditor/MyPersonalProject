using UnityEngine;

public class Rock : InteractObject, IReaction
{
    PlayerInteractor playerInteractor = null;
    PlayerInteract playerInteract = null;

    private void Awake()
    {
        playerInteractor = FindAnyObjectByType<PlayerInteractor>();
        playerInteract = FindAnyObjectByType<PlayerInteract>();
    }

    int hp;
    public Rock()
    {
        hp = 10;
    }

    public void Use()
    {
        if (hp >= 1)
        {
            hp -= 1;
            Debug.Log("남은 Hp : " + hp);
        }
        if (hp <= 0)
        {
            Breaking();
            Debug.Log("타겟 위치 : " + playerInteract.targetTransform);
        }
    }

    public void Breaking()
    {
        playerInteract.targeted = false;
        Destroy(gameObject);
        playerInteract.reactionObject = null;
    }
}

