using ECS;
using ECS.Fody;
using ECSUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ECSGame
{
    public class TrueWorldUISystem : AEntitySystem<World>,
        IInit<World>,
        IOnChange<World>
    {
        public void Init(World game)
        {
        }

        public void OnChange(World game)
        {

        }

        [After(typeof(TrueWorldSystem), nameof(TrueWorldSystem.FrameSeal))]
        public static void OnFrameSeal(World game)
        {
            var homePageWindow = UISystem.GetWindow<LoginUI.UI_HomePageWindow>();
            if (homePageWindow == null)
            {
                return;
            }
            homePageWindow.GameUIRefill(game);
        }
    }
}
