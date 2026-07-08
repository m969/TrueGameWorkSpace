using ECS;
using ECSUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ECSGame
{
    public class GameWorldSystem : AComponentSystem<Game, GameWorldComponent>,
    IInit<Game, GameWorldComponent>
    {
        public void Init(Game game, GameWorldComponent component)
        {
            var systemAssembly = game.GetComponent<ReloadComponent>().SystemAssembly;

            var gameWorld = TrueWorldSystem.Create(systemAssembly);
            gameWorld.Init();
            component.World = gameWorld;

            var actor = ActorSystem.Create(gameWorld, gameWorld.NewEntityId());
            ActorListSystem.AddActor(gameWorld, actor);
            actor.AddComponent<FramePlayComponent>();
            CollisionSystem.SetLayer(actor, 1);
            actor.Init();
            UnityAppStatic.MyActor = actor;

            var actor1 = ActorSystem.Create(gameWorld, gameWorld.NewEntityId());
            ActorListSystem.AddActor(gameWorld, actor1);
            actor1.AddComponent<FramePlayComponent>();
            CollisionSystem.SetLayer(actor1, 2);
            actor1.Init();
            UnityAppStatic.OtherActor = actor1;

            AISystem.StartBehaviour<AIBehaviour_Patrol>(actor1);
        }

        public static void Update(Game game)
        {
            if (game.TryGetComponent<GameWorldComponent>(out var component) == false)
            {
                return;
            }
            if (component.World == null)
            {
                return;
            }
            component.World.DriveEntityUpdate();
        }

        public static void FixedUpdate(Game game)
        {
            if (game.TryGetComponent<GameWorldComponent>(out var component) == false)
            {
                return;
            }
            if (component.World == null)
            {
                return;
            }
            component.World.DriveEntityFixedUpdate();
        }
    
        public static World GetWorld(Game game)
        {
            if (game.TryGetComponent<GameWorldComponent>(out var component) == false)
            {
                return null;
            }
            return component.World;
        }
    }
}
