using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using EvieEngineNEXT.GameSystems.ItemsCore;

namespace EvieShooterCore.Inventory
{
public class ItemQuantityWindow : MonoBehaviour
{

    [Header("Window")]

    [SerializeField]
    private GameObject window;

    [Header("Slider")]

    [SerializeField]
    private Slider quantitySlider;

    [Header("Buttons")]

    [SerializeField]
    private Button cancelButton;

    [SerializeField]
    private Button applyButton;

    [Header("Selected Quantity")]

    [SerializeField]
    private TMP_Text selectedQuantityText;
    [SerializeField]
    private TMP_Text maximumQuantityText;

    [Header("Values")]

    [SerializeField]
    private int minimumQuantity = 1;

    public int MinimumQuantity => minimumQuantity;

    public int MaximumQuantity
    {
        get;
        private set;
    }

    public int SelectedQuantity
    {
        get;
        private set;
    }

    private Action<int> onApply;
    private bool initialized;

    private int EffectiveMinimum => Mathf.Clamp(minimumQuantity, 1, MaximumQuantity);

    private GameItem currentItem;

    public GameItem CurrentItem => currentItem;

    private void Awake()
    {
        if (initialized)
            return; // Open may have initialized an inactive window first.

        InitializeWindow();
        Close();
    }

    private void InitializeWindow()
    {
        if (initialized)
            return;

        initialized = true;
        if (window == null)
            window = gameObject;

        if (quantitySlider != null)
        {
            quantitySlider.onValueChanged.RemoveListener(
                OnSliderChanged
            );

            quantitySlider.onValueChanged.AddListener(
                OnSliderChanged
            );
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveListener(
                Cancel
            );

            cancelButton.onClick.AddListener(
                Cancel
            );
        }

        if (applyButton != null)
        {
            applyButton.onClick.RemoveListener(
                Apply
            );

            applyButton.onClick.AddListener(
                Apply
            );
        }

    }

    public void Open(
        GameItem item,
        int maximumQuantity,
        Action<int> callback)
    {
        if (item == null)
        {
            Debug.LogWarning(
                "Missing item"
            );

            return;
        }

        if (maximumQuantity <= 0)
            return;

        InitializeWindow();
        currentItem = item;
        MaximumQuantity = maximumQuantity;

        onApply =
            callback;

        if (maximumQuantityText != null)
            maximumQuantityText.text = MaximumQuantity.ToString();

        if (quantitySlider != null)
        {
            quantitySlider.minValue =
                EffectiveMinimum;

            quantitySlider.maxValue =
                MaximumQuantity;

            quantitySlider.wholeNumbers =
                true;

            quantitySlider.SetValueWithoutNotify(
                EffectiveMinimum
            );
        }

        SelectedQuantity =
            EffectiveMinimum;

        UpdateSelectedQuantityText();

        if (window != null)
        {
            window.SetActive(true);
        }
    }

    private void OnSliderChanged(
        float value)
    {
        SelectedQuantity =
            Mathf.Clamp(
                Mathf.RoundToInt(value),
                EffectiveMinimum,
                MaximumQuantity
            );

        UpdateSelectedQuantityText();
    }

    private void UpdateSelectedQuantityText()
    {
        if (selectedQuantityText == null)
            return;

        selectedQuantityText.text =
            SelectedQuantity.ToString();
    }

    public void Apply()
    {
        int quantity =
            Mathf.Clamp(
                SelectedQuantity,
                EffectiveMinimum,
                MaximumQuantity
            );

        Action<int> callback =
            onApply;

        Close();

        if (callback != null)
        {
            callback.Invoke(
                quantity
            );
        }
    }

    public void Cancel()
    {
        Close();
    }

    public void Close()
    {
        onApply = null;
        currentItem = null;

        if (window != null)
        {
            window.SetActive(false);
        }
    }
}
}
