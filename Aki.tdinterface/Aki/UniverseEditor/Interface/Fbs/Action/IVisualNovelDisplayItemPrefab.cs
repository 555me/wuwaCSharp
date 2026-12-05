using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelDisplayItemPrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelDisplayItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelDisplayItemType.Image;
			}
			return (EVisualNovelDisplayItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PrefabId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelDisplayItemPrefab GetRootAsIVisualNovelDisplayItemPrefab(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelDisplayItemPrefab(_bb, default);
	}

	public static IVisualNovelDisplayItemPrefab GetRootAsIVisualNovelDisplayItemPrefab(ByteBuffer _bb, IVisualNovelDisplayItemPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelDisplayItemPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelDisplayItemPrefab> CreateIVisualNovelDisplayItemPrefab(FlatBufferBuilder builder, EVisualNovelDisplayItemType Type = EVisualNovelDisplayItemType.Image, int PrefabId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPrefabId(builder, PrefabId);
		AddType(builder, Type);
		return EndIVisualNovelDisplayItemPrefab(builder);
	}

	public static void StartIVisualNovelDisplayItemPrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelDisplayItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPrefabId(FlatBufferBuilder builder, int prefabId)
	{
		builder.AddInt(1, prefabId, 0);
	}

	public static Offset<IVisualNovelDisplayItemPrefab> EndIVisualNovelDisplayItemPrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelDisplayItemPrefab>(builder.EndTable());
	}

	public IVisualNovelDisplayItemPrefabT UnPack()
	{
		IVisualNovelDisplayItemPrefabT visualNovelDisplayItemPrefabT = new IVisualNovelDisplayItemPrefabT();
		UnPackTo(visualNovelDisplayItemPrefabT);
		return visualNovelDisplayItemPrefabT;
	}

	public void UnPackTo(IVisualNovelDisplayItemPrefabT _o)
	{
		_o.Type = Type;
		_o.PrefabId = PrefabId;
	}

	public static Offset<IVisualNovelDisplayItemPrefab> Pack(FlatBufferBuilder builder, IVisualNovelDisplayItemPrefabT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelDisplayItemPrefab(builder, _o.Type, _o.PrefabId);
	}
}
