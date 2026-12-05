using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IVoxelInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EnvType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVoxelInfo GetRootAsIVoxelInfo(ByteBuffer _bb)
	{
		return GetRootAsIVoxelInfo(_bb, default);
	}

	public static IVoxelInfo GetRootAsIVoxelInfo(ByteBuffer _bb, IVoxelInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVoxelInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVoxelInfo> CreateIVoxelInfo(FlatBufferBuilder builder, int EnvType = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEnvType(builder, EnvType);
		return EndIVoxelInfo(builder);
	}

	public static void StartIVoxelInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEnvType(FlatBufferBuilder builder, int envType)
	{
		builder.AddInt(0, envType, 0);
	}

	public static Offset<IVoxelInfo> EndIVoxelInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVoxelInfo>(builder.EndTable());
	}

	public IVoxelInfoT UnPack()
	{
		IVoxelInfoT voxelInfoT = new IVoxelInfoT();
		UnPackTo(voxelInfoT);
		return voxelInfoT;
	}

	public void UnPackTo(IVoxelInfoT _o)
	{
		_o.EnvType = EnvType;
	}

	public static Offset<IVoxelInfo> Pack(FlatBufferBuilder builder, IVoxelInfoT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVoxelInfo(builder, _o.EnvType);
	}
}
