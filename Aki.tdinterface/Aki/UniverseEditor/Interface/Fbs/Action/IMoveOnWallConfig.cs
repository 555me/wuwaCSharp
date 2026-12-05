using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveOnWallConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? WallDetectDir
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveOnWallConfig GetRootAsIMoveOnWallConfig(ByteBuffer _bb)
	{
		return GetRootAsIMoveOnWallConfig(_bb, default);
	}

	public static IMoveOnWallConfig GetRootAsIMoveOnWallConfig(ByteBuffer _bb, IMoveOnWallConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveOnWallConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveOnWallConfig> CreateIMoveOnWallConfig(FlatBufferBuilder builder, Offset<IVectorInfo> WallDetectDirOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddWallDetectDir(builder, WallDetectDirOffset);
		return EndIMoveOnWallConfig(builder);
	}

	public static void StartIMoveOnWallConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddWallDetectDir(FlatBufferBuilder builder, Offset<IVectorInfo> wallDetectDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, wallDetectDirOffset.Value, 0);
	}

	public static Offset<IMoveOnWallConfig> EndIMoveOnWallConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveOnWallConfig>(builder.EndTable());
	}

	public IMoveOnWallConfigT UnPack()
	{
		IMoveOnWallConfigT moveOnWallConfigT = new IMoveOnWallConfigT();
		UnPackTo(moveOnWallConfigT);
		return moveOnWallConfigT;
	}

	public void UnPackTo(IMoveOnWallConfigT _o)
	{
		_o.WallDetectDir = (WallDetectDir.HasValue ? WallDetectDir.Value.UnPack() : null);
	}

	public static Offset<IMoveOnWallConfig> Pack(FlatBufferBuilder builder, IMoveOnWallConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> wallDetectDirOffset = ((_o.WallDetectDir == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.WallDetectDir));
		return CreateIMoveOnWallConfig(builder, wallDetectDirOffset);
	}
}
