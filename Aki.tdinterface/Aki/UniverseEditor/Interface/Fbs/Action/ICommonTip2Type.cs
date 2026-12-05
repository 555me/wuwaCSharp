using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTip2Type : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTip2Type Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTip2Type.PrepareCountdown;
			}
			return (ECommonTip2Type)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonTip2Type GetRootAsICommonTip2Type(ByteBuffer _bb)
	{
		return GetRootAsICommonTip2Type(_bb, default);
	}

	public static ICommonTip2Type GetRootAsICommonTip2Type(ByteBuffer _bb, ICommonTip2Type obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTip2Type __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonTip2Type> CreateICommonTip2Type(FlatBufferBuilder builder, ECommonTip2Type Type = ECommonTip2Type.PrepareCountdown)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICommonTip2Type(builder);
	}

	public static void StartICommonTip2Type(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTip2Type type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICommonTip2Type> EndICommonTip2Type(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTip2Type>(builder.EndTable());
	}

	public ICommonTip2TypeT UnPack()
	{
		ICommonTip2TypeT commonTip2TypeT = new ICommonTip2TypeT();
		UnPackTo(commonTip2TypeT);
		return commonTip2TypeT;
	}

	public void UnPackTo(ICommonTip2TypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICommonTip2Type> Pack(FlatBufferBuilder builder, ICommonTip2TypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonTip2Type(builder, _o.Type);
	}
}
