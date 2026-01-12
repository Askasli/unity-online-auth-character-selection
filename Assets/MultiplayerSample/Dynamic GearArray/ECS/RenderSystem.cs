using Leopotam.EcsLite;
using Unity.Mathematics;
using UnityEngine;


/*
public class RenderSystem : IEcsInitSystem, IEcsRunSystem
{
    ComputeBuffer _gpu; int _max = 2048;
    Material _mat; MeshLibrary _lib; Bounds _bounds;
    ComputeBuffer _args;

    public void Init (IEcsSystems s)
    {
        _gpu  = new ComputeBuffer(_max, System.Runtime.InteropServices.Marshal.SizeOf<MageGPU>());
        uint[] args = {0,0,0,0,0};
        _args = new ComputeBuffer(1, args.Length * sizeof(uint), ComputeBufferType.IndirectArguments);
        _args.SetData(args);
        _mat.enableInstancing = true;
        _mat.SetBuffer(\"_MageData\", _gpu);
    }

    public void Run (IEcsSystems s)
    {
        var world = s.GetWorld();
        var pApp  = world.GetPool<Appearance>();
        var pTr   = world.GetPool<Unity.TransformRef>();   // ссылка на Transform
        var buf   = new MageGPU[_max]; int count = 0;

        foreach (var e in world.Filter<Appearance>().Inc<Unity.TransformRef>().End())
        {
            ref var a = ref pApp.Get(e);
            buf[count++] = new MageGPU {
                model  = pTr.Get(e).value.localToWorldMatrix,
                slices = new uint4(a.headSlice, a.bodySlice, a.shoesSlice, a.cloakSlice),
                tint   = a.tint
            };
        }
        if (count == 0) return;
        _gpu.SetData(buf,0,0,count);

        // args: indexCountPerInstance, instanceCount…
        uint[] args = { _lib.GetMesh(0,0).GetIndexCount(0), (uint)count, 0, 0, 0 };
        _args.SetData(args);

        Graphics.DrawMeshInstancedIndirect(_lib.GetMesh(0,0), 0, _mat, _bounds, _args);
    }
}
*/