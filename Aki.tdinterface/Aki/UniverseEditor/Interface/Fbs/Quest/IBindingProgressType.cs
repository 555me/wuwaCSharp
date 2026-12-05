using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IBindingProgressType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBindingProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBindingProgressType.PlayerHavingItemCount;
			}
			return (EBindingProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBindingProgressType GetRootAsIBindingProgressType(ByteBuffer _bb)
	{
		return GetRootAsIBindingProgressType(_bb, default);
	}

	public static IBindingProgressType GetRootAsIBindingProgressType(ByteBuffer _bb, IBindingProgressType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBindingProgressType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBindingProgressType> CreateIBindingProgressType(FlatBufferBuilder builder, EBindingProgressType Type = EBindingProgressType.PlayerHavingItemCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBindingProgressType(builder);
	}

	public static void StartIBindingProgressType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBindingProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBindingProgressType> EndIBindingProgressType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBindingProgressType>(builder.EndTable());
	}

	public IBindingProgressTypeT UnPack()
	{
		IBindingProgressTypeT bindingProgressTypeT = new IBindingProgressTypeT();
		UnPackTo(bindingProgressTypeT);
		return bindingProgressTypeT;
	}

	public void UnPackTo(IBindingProgressTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBindingProgressType> Pack(FlatBufferBuilder builder, IBindingProgressTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBindingProgressType(builder, _o.Type);
	}
}
