using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalMatchBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalMatchBase GetRootAsIElementalMatchBase(ByteBuffer _bb)
	{
		return GetRootAsIElementalMatchBase(_bb, default);
	}

	public static IElementalMatchBase GetRootAsIElementalMatchBase(ByteBuffer _bb, IElementalMatchBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalMatchBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalMatchBase> CreateIElementalMatchBase(FlatBufferBuilder builder, EElementalType Type = EElementalType.Fire)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIElementalMatchBase(builder);
	}

	public static void StartIElementalMatchBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IElementalMatchBase> EndIElementalMatchBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalMatchBase>(builder.EndTable());
	}

	public IElementalMatchBaseT UnPack()
	{
		IElementalMatchBaseT elementalMatchBaseT = new IElementalMatchBaseT();
		UnPackTo(elementalMatchBaseT);
		return elementalMatchBaseT;
	}

	public void UnPackTo(IElementalMatchBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IElementalMatchBase> Pack(FlatBufferBuilder builder, IElementalMatchBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIElementalMatchBase(builder, _o.Type);
	}
}
