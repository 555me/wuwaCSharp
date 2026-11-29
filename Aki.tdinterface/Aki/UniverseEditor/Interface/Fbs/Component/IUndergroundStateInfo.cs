using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IUndergroundStateInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateId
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

	public IVectorInfo? RestartPos
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IUndergroundStateInfo GetRootAsIUndergroundStateInfo(ByteBuffer _bb)
	{
		return GetRootAsIUndergroundStateInfo(_bb, default);
	}

	public static IUndergroundStateInfo GetRootAsIUndergroundStateInfo(ByteBuffer _bb, IUndergroundStateInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUndergroundStateInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUndergroundStateInfo> CreateIUndergroundStateInfo(FlatBufferBuilder builder, int StateId = 0, Offset<IVectorInfo> RestartPosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRestartPos(builder, RestartPosOffset);
		AddStateId(builder, StateId);
		return EndIUndergroundStateInfo(builder);
	}

	public static void StartIUndergroundStateInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(0, stateId, 0);
	}

	public static void AddRestartPos(FlatBufferBuilder builder, Offset<IVectorInfo> restartPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, restartPosOffset.Value, 0);
	}

	public static Offset<IUndergroundStateInfo> EndIUndergroundStateInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUndergroundStateInfo>(builder.EndTable());
	}

	public IUndergroundStateInfoT UnPack()
	{
		IUndergroundStateInfoT undergroundStateInfoT = new IUndergroundStateInfoT();
		UnPackTo(undergroundStateInfoT);
		return undergroundStateInfoT;
	}

	public void UnPackTo(IUndergroundStateInfoT _o)
	{
		_o.StateId = StateId;
		_o.RestartPos = (RestartPos.HasValue ? RestartPos.Value.UnPack() : null);
	}

	public static Offset<IUndergroundStateInfo> Pack(FlatBufferBuilder builder, IUndergroundStateInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> restartPosOffset = ((_o.RestartPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RestartPos));
		return CreateIUndergroundStateInfo(builder, _o.StateId, restartPosOffset);
	}
}
