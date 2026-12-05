using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWoodElementalMatch : IFlatbufferObject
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

	public static IWoodElementalMatch GetRootAsIWoodElementalMatch(ByteBuffer _bb)
	{
		return GetRootAsIWoodElementalMatch(_bb, default);
	}

	public static IWoodElementalMatch GetRootAsIWoodElementalMatch(ByteBuffer _bb, IWoodElementalMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodElementalMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWoodElementalMatch> CreateIWoodElementalMatch(FlatBufferBuilder builder, EElementalType Type = EElementalType.Fire)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWoodElementalMatch(builder);
	}

	public static void StartIWoodElementalMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWoodElementalMatch> EndIWoodElementalMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodElementalMatch>(builder.EndTable());
	}

	public IWoodElementalMatchT UnPack()
	{
		IWoodElementalMatchT woodElementalMatchT = new IWoodElementalMatchT();
		UnPackTo(woodElementalMatchT);
		return woodElementalMatchT;
	}

	public void UnPackTo(IWoodElementalMatchT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWoodElementalMatch> Pack(FlatBufferBuilder builder, IWoodElementalMatchT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWoodElementalMatch(builder, _o.Type);
	}
}
