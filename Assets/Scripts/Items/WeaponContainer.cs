using UnityEngine;

public class WeaponContainer : Interactable
{
    public GameObject weaponInContainer;

    private bool taken;

    public override void Interact()
    {
        Debug.Log("Try");
        if (taken)
            return;

        if (!GameManager.Instance.HasAllParts())
        {
            UIMessage.Instance.Show(
                $"Нужно собрать детали ({GameManager.Instance.collectedParts}/{GameManager.Instance.requiredParts})");
            return;
        }

        Debug.Log("TRY");
        taken = true;

        weaponInContainer.SetActive(false);

        WeaponManager.Instance.TakeWeapon();
    }
}