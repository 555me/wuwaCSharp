using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelCgBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelCgType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return (EVisualNovelCgType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelCgBase GetRootAsIVisualNovelCgBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelCgBase(_bb, default);
	}

	public static IVisualNovelCgBase GetRootAsIVisualNovelCgBase(ByteBuffer _bb, IVisualNovelCgBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelCgBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelCgBase> CreateIVisualNovelCgBase(FlatBufferBuilder builder, EVisualNovelCgType Type = EVisualNovelCgType.LoadPrefab)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelCgBase(builder);
	}

	public static void StartIVisualNovelCgBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelCgType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelCgBase> EndIVisualNovelCgBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelCgBase>(builder.EndTable());
	}

	public IVisualNovelCgBaseT UnPack()
	{
		IVisualNovelCgBaseT visualNovelCgBaseT = new IVisualNovelCgBaseT();
		UnPackTo(visualNovelCgBaseT);
		return visualNovelCgBaseT;
	}

	public void UnPackTo(IVisualNovelCgBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelCgBase> Pack(FlatBufferBuilder builder, IVisualNovelCgBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelCgBase(builder, _o.Type);
	}
}
