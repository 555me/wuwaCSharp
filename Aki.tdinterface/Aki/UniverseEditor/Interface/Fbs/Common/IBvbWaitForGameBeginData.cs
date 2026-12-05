using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbWaitForGameBeginData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbWaitForGameBeginData GetRootAsIBvbWaitForGameBeginData(ByteBuffer _bb)
	{
		return GetRootAsIBvbWaitForGameBeginData(_bb, default);
	}

	public static IBvbWaitForGameBeginData GetRootAsIBvbWaitForGameBeginData(ByteBuffer _bb, IBvbWaitForGameBeginData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbWaitForGameBeginData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbWaitForGameBeginData> CreateIBvbWaitForGameBeginData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbWaitForGameBeginData(builder);
	}

	public static void StartIBvbWaitForGameBeginData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbWaitForGameBeginData> EndIBvbWaitForGameBeginData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbWaitForGameBeginData>(builder.EndTable());
	}

	public IBvbWaitForGameBeginDataT UnPack()
	{
		IBvbWaitForGameBeginDataT bvbWaitForGameBeginDataT = new IBvbWaitForGameBeginDataT();
		UnPackTo(bvbWaitForGameBeginDataT);
		return bvbWaitForGameBeginDataT;
	}

	public void UnPackTo(IBvbWaitForGameBeginDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbWaitForGameBeginData> Pack(FlatBufferBuilder builder, IBvbWaitForGameBeginDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbWaitForGameBeginData(builder, _o.Type);
	}
}
