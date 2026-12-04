using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewHUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _commonText;
    [SerializeField] private TMP_Text _uncommonText;
    [SerializeField] private TMP_Text _rareText;
    [SerializeField] private TMP_Text _timerText;
    private List<ChecklistItemUI> _checklistItem = new List<ChecklistItemUI>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetRequiredItems(List<GameObject> items)
    {
        Debug.Log("4. Building checklist, items: " + items.Count);
        for (int i = 0; i < items.Count; i++)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab, _checklistParent);
            checklistItem.SetItem(items[i]);
            _checklistItem.Add(checklistItem);
        }
    }
    public void KickedItem(GameObject item)
    {
        for (int i = 0; i < _checklistItem.Count; i++)
        {
            if (_checklistItem[i]._requiredItem == item)
            {
                _checklistItem[i].FoundItem();
            }
        }
    }
    // Update is called once per frame
    public void UpdatePointsText(int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonText.text = "Common: " + commonPoints;
        _uncommonText.text = "Uncommon: " + uncommonPoints;
        _rareText.text = "Rare: " + rarePoints;
    }
    public void UpdateTimerText(float timeLeft)
    {
        _timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }
}
