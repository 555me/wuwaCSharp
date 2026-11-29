using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelDisplayItemClose : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelDisplayItemClose GetRootAsIVisualNovelDisplayItemClose(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelDisplayItemClose(_bb, default);
	}

	public static IVisualNovelDisplayItemClose GetRootAsIVisualNovelDisplayItemClose(ByteBuffer _bb, IVisualNovelDisplayItemClose obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelDisplayItemClose __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelDisplayItemClose> CreateIVisualNovelDisplayItemClose(FlatBufferBuilder builder, EVisualNovelDisplayItemType Type = EVisualNovelDisplayItemType.Image)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelDisplayItemClose(builder);
	}

	public static void StartIVisualNovelDisplayItemClose(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelDisplayItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelDisplayItemClose> EndIVisualNovelDisplayItemClose(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelDisplayItemClose>(builder.EndTable());
	}

	public IVisualNovelDisplayItemCloseT UnPack()
	{
		IVisualNovelDisplayItemCloseT visualNovelDisplayItemCloseT = new IVisualNovelDisplayItemCloseT();
		UnPackTo(visualNovelDisplayItemCloseT);
		return visualNovelDisplayItemCloseT;
	}

	public void UnPackTo(IVisualNovelDisplayItemCloseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelDisplayItemClose> Pack(FlatBufferBuilder builder, IVisualNovelDisplayItemCloseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelDisplayItemClose(builder, _o.Type);
	}
}
