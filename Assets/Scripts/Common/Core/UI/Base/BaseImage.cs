using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Common.UI.Base
{
    [RequireComponent(typeof(Image))]
    public class BaseImage<T> : BaseUI<T> where T : Enum
    {
        private Image _image;

        protected Image TargetImage
        {
            get
            {
                if (_image == null)
                    _image = GetComponent<Image>();

                return _image;
            }
        }

        public void SetSprite(Sprite sprite)
        {
            TargetImage.sprite = sprite;
        }

        public void SetColor(Color color)
        {
            TargetImage.color = color;
        }

        public void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
    }
}
