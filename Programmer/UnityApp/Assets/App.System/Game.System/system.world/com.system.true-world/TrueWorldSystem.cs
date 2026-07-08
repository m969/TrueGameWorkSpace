using ECS;
using ECSUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ECSGame
{
    public interface IOnFrameUpdate : IDispatch
    {
        void OnFrameUpdate(World world, long determineFrame);
    }

    public class TrueWorldSystem : AEntitySystem<World>,
    IInit<World>,
    IUpdate<World>
    {
        public static World Create(Assembly systemAssembly)
        {
            var world = EcsNodeSystem.Create<World>(EcsType.World, systemAssembly);
            world.AddComponent<ActorListComponent>();
            world.AddComponent<TrueWorldPlayComponent>();
            world.AddComponent<TrueWorldCollisionComponent>();
            world.AddComponent<TrueWorldPlayForecastComponent>();
            return world;
        }

        public void Init(World world)
        {
            world.TSRandom = new TrueSync.TSRandom(1);
            world.StartFrameTime = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
        }

        /// <summary>
        /// 封帧
        /// </summary>
        public static void FrameSeal(World world)
        {
            // 确定帧更新
            world.DetermineFrame = world.NextFrame;
            world.NextFrame++;
        }

        // 帧同步核心逻辑
        public void Update(World world)
        {
            // 计算下一帧理论执行时间
            long nextFrameTime = world.NextFrame * world.FrameInterval + world.StartFrameTime;

            // 等待到下一帧时间
            if ((DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond) < nextFrameTime)
            {
                return;
            }

            var determineFrame = world.NextFrame;
            FrameSeal(world);

            // 处理确定帧逻辑

            // 碰撞检测处理
            TrueWorldCollisionSystem.FrameUpdate(world, determineFrame);

            // AI逻辑处理
            TrueWorldAISystem.FrameUpdate(world, determineFrame);

            world.Dispatch<IOnFrameUpdate>(system => system.OnFrameUpdate(world, determineFrame));

            // 模拟播放运行
            TrueWorldPlaySystem.FrameUpdate(world, determineFrame);

            // 模拟预测运行
            TrueWorldPlayForecastSystem.FrameUpdate(world, determineFrame);
        }
    }
}
