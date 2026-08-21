using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance;

    public GameObject weaponInHands;

    public bool HasWeapon { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        weaponInHands.SetActive(false);
    }

    public void TakeWeapon()
    {
        HasWeapon = true;
        weaponInHands.SetActive(true);

        Debug.Log("Оружие получено!");
    }
}