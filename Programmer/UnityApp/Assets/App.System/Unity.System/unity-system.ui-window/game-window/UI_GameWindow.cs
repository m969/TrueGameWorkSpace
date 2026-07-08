using ECS;
using ECS.Fody;
using ECSGame;
using ECSUnity;
using FairyGUI;
using UnityEngine;

namespace GameUI
{
    public partial class UI_GameWindow : IUIWindow
    {
        public void Awake()
        {
            UIWindowHelper.BindClickEvent(this);

            m_nLeftMenu.onClickItem.Set((context) =>
            {
                //ConsoleLog.Debug("LeftMenu Clicked: " + ((GObject)context.data).name);
                var index = m_nLeftMenu.GetChildIndex((GObject)context.data);
                if (index == 4)
                {

                }
            });
        }

        public void OnHide()
        {
        }

        public void OnShow()
        {
        }

    }
}