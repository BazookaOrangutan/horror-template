using UnityEngine;

public class LootBox : Interactable
{
    [Header("Models")]
    public GameObject closedModel;
    public GameObject openedModel;

    private bool opened = false;

    public override void Interact()
    {
        if (opened)
            return;

        opened = true;

        closedModel.SetActive(false);
        openedModel.SetActive(true);

        GameManager.Instance.CollectPart();
    }
}