using ECS;
using ECS.Fody;
using ECSGame;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ECSUnity
{
    public class TrueWorldFrameUpdateSystem : AEntitySystem<World>,
        IOnFrameUpdate
    {
        public void OnFrameUpdate(World world, long determineFrame)
        {
            TrueGameInputSystem.OnFrameUpdate(world, determineFrame);
        }
    }
}
