using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelActivityActionConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelSubType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return (EVisualNovelSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelActivityActionConfigBase GetRootAsIVisualNovelActivityActionConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelActivityActionConfigBase(_bb, default);
	}

	public static IVisualNovelActivityActionConfigBase GetRootAsIVisualNovelActivityActionConfigBase(ByteBuffer _bb, IVisualNovelActivityActionConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelActivityActionConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelActivityActionConfigBase> CreateIVisualNovelActivityActionConfigBase(FlatBufferBuilder builder, EVisualNovelSubType Type = EVisualNovelSubType.SolarSchool)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelActivityActionConfigBase(builder);
	}

	public static void StartIVisualNovelActivityActionConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelActivityActionConfigBase> EndIVisualNovelActivityActionConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelActivityActionConfigBase>(builder.EndTable());
	}

	public IVisualNovelActivityActionConfigBaseT UnPack()
	{
		IVisualNovelActivityActionConfigBaseT visualNovelActivityActionConfigBaseT = new IVisualNovelActivityActionConfigBaseT();
		UnPackTo(visualNovelActivityActionConfigBaseT);
		return visualNovelActivityActionConfigBaseT;
	}

	public void UnPackTo(IVisualNovelActivityActionConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelActivityActionConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelActivityActionConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelActivityActionConfigBase(builder, _o.Type);
	}
}
