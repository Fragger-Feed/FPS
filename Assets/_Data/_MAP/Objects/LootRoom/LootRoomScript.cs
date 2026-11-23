using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LootRoomScript : InteractableOject
{
    [SerializeField] private Weapon_DataScript[] weaponLootPool;
    [SerializeField] private ActiveItem_DataScript[] activeItemLootPool;
    [SerializeField] private PassiveItem_DataScript[] passiveItemLootPool;

    private Item_DataScript[][] pools;

    private Item_DataScript replacingItem;
    private List<Item_DataScript> items = new List<Item_DataScript>();

    private PlayerController player;
    private PlayerInventory inventory;

    private bool interacted;

    private void Awake()
    {
        pools = new Item_DataScript[][] { weaponLootPool, activeItemLootPool, passiveItemLootPool };
    }

    public override void Interact(PlayerController _player)
    {
        if (interacted) return;

        player = _player;
        inventory = player.playerInventory;
        inventory.activeLootScript = this;
        inventory.lootCanvas.SetActive(true);
        inventory.choosePanel.SetActive(true);
        inventory.replacePanel.SetActive(false);

        player.ControllingData.Player.Get().SetActive(false);
        Cursor.lockState = CursorLockMode.None;

        if (items.Count == 0)
        {
            for (int i = 0; i < 3; i++)
            {
                Item_DataScript item = RollItem();
                items.Add(item);
            }
        }

        for (int i = 0; i < 3; i++)
        {
            if (items[i] == null) continue;

            if (items[i].icon != null)
                inventory.chooseItemSlots[i].transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = items[i].icon;

            inventory.chooseItemSlots[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = items[i].itemName;

            inventory.chooseItemSlots[i].transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = items[i].description;
        }
    }

    public void OnItemSelection(GameObject slot)
    {
        Item_DataScript item = items[Array.IndexOf(inventory.chooseItemSlots, slot)];
        Inventory_Data inventoryData = inventory.InventoryData;
        if (item is Weapon_DataScript weapon)
        {
            bool full = true;
            for (int i = 0; i < inventoryData.WeaponsList.Count; i++)
            {
                if (inventoryData.WeaponsList[i] == null)
                {
                    inventoryData.WeaponsList[i] = weapon;
                    UpdateAndDissableAll();
                    full = false;
                    break;
                }
            }
            if (full)
                Replace(weapon);
        }
        else if (item is ActiveItem_DataScript active)
        {
            bool full = true;
            for (int i = 0; i < inventoryData.ActiveItemsList.Count; i++)
            {
                if (inventoryData.ActiveItemsList[i] == null)
                {
                    inventoryData.ActiveItemsList[i] = active;
                    UpdateAndDissableAll();
                    full = false;
                    break;
                }
            }
            if (full)
                Replace(active);
        }
        else if (item is PassiveItem_DataScript passive)
        {
            player.playerInventory.InventoryData.PassiveItemList.Add(passive);
            UpdateAndDissableAll();
        }
    }

    private void Replace(Item_DataScript item)
    {
        inventory.replacePanel.SetActive(true);
        inventory.choosePanel.SetActive(false);
        replacingItem = item;

        if (item is Weapon_DataScript weapon)
        {
            inventory.itemCategory[0].SetActive(true);
            inventory.itemCategory[1].SetActive(false);

            for (int i = 0; i < inventory.equipedWeaponsSlots.Length; i++)
            {
                if (player.playerInventory.InventoryData.WeaponsList[i].icon != null)
                    inventory.equipedWeaponsSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = player.playerInventory.InventoryData.WeaponsList[i].icon;
            }
        }
        else if (item is ActiveItem_DataScript active)
        {
            inventory.itemCategory[0].SetActive(false);
            inventory.itemCategory[1].SetActive(true);
            for (int i = 0; i < inventory.equipedActiveItemSlots.Length; i++)
            {
                if (player.playerInventory.InventoryData.ActiveItemsList[i].icon != null)
                    inventory.equipedActiveItemSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = player.playerInventory.InventoryData.ActiveItemsList[i].icon;
            }
        }
        if (item.icon != null)
            inventory.replacingObject.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = item.icon;
    }

    public void OnChooseHover(Animator anim)
    {
        anim.SetBool("Hovered", true);
    }

    public void OnChooseHoverExit(Animator anim)
    {
        anim.SetBool("Hovered", false);
    }

    public void OnReplaceHover(GameObject obj)
    {
        inventory.replacingObject.transform.position = new Vector3(inventory.replacingObject.transform.position.x, obj.transform.position.y, inventory.replacingObject.transform.position.z);
    }

    public void OnReplace(GameObject obj)
    {
        if (replacingItem is Weapon_DataScript weapon)
        {
            player.playerInventory.InventoryData.WeaponsList[Array.IndexOf(inventory.equipedWeaponsSlots, obj)] = weapon;
        }
        else if (replacingItem is ActiveItem_DataScript activeItem)
        {
            player.playerInventory.InventoryData.ActiveItemsList[Array.IndexOf(inventory.equipedActiveItemSlots, obj)] = activeItem;
        }
        UpdateAndDissableAll();
    }

    private void UpdateAndDissableAll()
    {
        inventory.lootCanvas.SetActive(false);
        inventory.choosePanel.SetActive(false);
        inventory.replacePanel.SetActive(false);

        replacingItem = null;

        interacted = true;

        Cursor.lockState = CursorLockMode.Locked;
        player.ControllingData.Player.Get().SetActive(true);

        player.playerInventory.UpdateSlots();
        player.playerInventory.UpdateWeapon();
        player.playerInventory.UpdateActiveItemSlots();
        player.playerInventory.EnableAllPassives();
    }

    private Item_DataScript RollItem()
    {
        Item_DataScript[] itemPool = pools[UnityEngine.Random.Range(0, pools.Length)];

        if (itemPool.Length == 0) return null;

        return itemPool[UnityEngine.Random.Range(0, itemPool.Length)];
    }
}