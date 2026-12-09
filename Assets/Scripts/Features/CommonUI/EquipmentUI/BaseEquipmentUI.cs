using System;
using Assets.Scripts.Common.UI.Base;
using Scripts.Constants;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Scripts.Features.CommonUI.EquipmentUI
{
    public class BaseEquipmentUI<T> : BaseUI<T> where T : Enum
    {
        [SerializeField] BaseButton _button;
        [SerializeField] TextMeshProUGUI _textMesh;
        [SerializeField] Image _image;
        [FormerlySerializedAs("_equipementId")]
        [SerializeField] string _equipmentId;
        [SerializeField] EquipmentType _equipmentType;

        Action<string, EquipmentType> _onClick;

        public string EquipmentId => _equipmentId;
        public EquipmentType EquipmentType => _equipmentType;

        protected virtual void Awake()
        {
            gameObject.name = Key.ToString();
            _button.onClick.AddListener(NotifyClick);
        }

        protected virtual void OnDestroy()
        {
            if (_button)
                _button.onClick.RemoveListener(NotifyClick);
        }

        public void SetActive(bool value) => gameObject.SetActive(value);

        public bool IsEnabled
        {
            get => _button.interactable;
            set
            {
                _button.interactable = value;
                SetActiveView(value);
            }
        }

        public void SetListener(Action<string, EquipmentType> action) => _onClick = action;

        public void RemoveAllListeners() => _onClick = null;

        void SetActiveView(bool isActive)
        {
            foreach (Transform childTransform in GetComponentsInChildren<Transform>())
            {

                if (childTransform.GetComponent<TMP_Text>() == null)
                {
                    continue;
                }

                if (!childTransform.TryGetComponent<CanvasGroup>(out var canvasGroup))
                {
                    canvasGroup = childTransform.gameObject.AddComponent<CanvasGroup>();
                }

                canvasGroup.alpha = isActive ? 1.0f : 0.2f;
                canvasGroup.interactable = isActive;
                canvasGroup.blocksRaycasts = isActive;
            }
        }

        public string GetText() => _textMesh.text;
        public void SetText(string text) => _textMesh.text = text;

        public Sprite GetSprite() => _image.sprite;
        public void SetSprite(Sprite sprite) => _image.sprite = sprite;

        public void SetEquipmentId(string equipmentId) => _equipmentId = equipmentId;
        public void SetEquipmentType(EquipmentType equipmentType) => _equipmentType = equipmentType;

        void NotifyClick()
        {
            _onClick?.Invoke(_equipmentId, _equipmentType);
        }
    }
}
