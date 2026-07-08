using ECS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TrueSync;

namespace ECSGame
{
    public class TrueWorldPlayForecastSystem : AComponentSystem<World, TrueWorldPlayForecastComponent>,
IAwake<World, TrueWorldPlayForecastComponent>,
IInit<World, TrueWorldPlayForecastComponent>
    {
        public void Awake(World game, TrueWorldPlayForecastComponent component)
        {
        }

        public void Init(World game, TrueWorldPlayForecastComponent component)
        {
        }

        public static void FrameUpdate(World world, long determineFrame)
        {
            if (!world.TryGetComponent<TrueWorldPlayForecastComponent>(out var component))
            {
                return;
            }

            var actors = world.Id2Children.Values.ToArray();
            foreach (var entity in actors)
            {
                if (entity is Actor actor)
                {
                    if (actor.GetComponent<FramePlayComponent>() is { } component2)
                    {
                        ActorPlaySystem.FrameUpdate(actor, component2, determineFrame);
                    }
                }
            }
        }
    }
}
