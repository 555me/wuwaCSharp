using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBossStateViewStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBossStateViewStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBossStateViewStyle.DoubleView;
			}
			return (EBossStateViewStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBossStateViewStyle GetRootAsIBossStateViewStyle(ByteBuffer _bb)
	{
		return GetRootAsIBossStateViewStyle(_bb, default);
	}

	public static IBossStateViewStyle GetRootAsIBossStateViewStyle(ByteBuffer _bb, IBossStateViewStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossStateViewStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBossStateViewStyle> CreateIBossStateViewStyle(FlatBufferBuilder builder, EBossStateViewStyle Type = EBossStateViewStyle.DoubleView)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBossStateViewStyle(builder);
	}

	public static void StartIBossStateViewStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBossStateViewStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBossStateViewStyle> EndIBossStateViewStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBossStateViewStyle>(builder.EndTable());
	}

	public IBossStateViewStyleT UnPack()
	{
		IBossStateViewStyleT bossStateViewStyleT = new IBossStateViewStyleT();
		UnPackTo(bossStateViewStyleT);
		return bossStateViewStyleT;
	}

	public void UnPackTo(IBossStateViewStyleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBossStateViewStyle> Pack(FlatBufferBuilder builder, IBossStateViewStyleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBossStateViewStyle(builder, _o.Type);
	}
}
