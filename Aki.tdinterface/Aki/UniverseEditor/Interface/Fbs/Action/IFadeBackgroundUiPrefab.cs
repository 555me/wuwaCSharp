using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundUiPrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundType.Spine;
			}
			return (EFadeBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFadeBackgroundUiPrefabBlackScreenWhiteText? PrefabType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFadeBackgroundUiPrefabBlackScreenWhiteText).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundUiPrefab GetRootAsIFadeBackgroundUiPrefab(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundUiPrefab(_bb, default);
	}

	public static IFadeBackgroundUiPrefab GetRootAsIFadeBackgroundUiPrefab(ByteBuffer _bb, IFadeBackgroundUiPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundUiPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeBackgroundUiPrefab> CreateIFadeBackgroundUiPrefab(FlatBufferBuilder builder, EFadeBackgroundType Type = EFadeBackgroundType.Spine, Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> PrefabTypeOffset = default(Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPrefabType(builder, PrefabTypeOffset);
		AddType(builder, Type);
		return EndIFadeBackgroundUiPrefab(builder);
	}

	public static void StartIFadeBackgroundUiPrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPrefabType(FlatBufferBuilder builder, Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> prefabTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, prefabTypeOffset.Value, 0);
	}

	public static Offset<IFadeBackgroundUiPrefab> EndIFadeBackgroundUiPrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundUiPrefab>(builder.EndTable());
	}

	public IFadeBackgroundUiPrefabT UnPack()
	{
		IFadeBackgroundUiPrefabT fadeBackgroundUiPrefabT = new IFadeBackgroundUiPrefabT();
		UnPackTo(fadeBackgroundUiPrefabT);
		return fadeBackgroundUiPrefabT;
	}

	public void UnPackTo(IFadeBackgroundUiPrefabT _o)
	{
		_o.Type = Type;
		_o.PrefabType = (PrefabType.HasValue ? PrefabType.Value.UnPack() : null);
	}

	public static Offset<IFadeBackgroundUiPrefab> Pack(FlatBufferBuilder builder, IFadeBackgroundUiPrefabT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText> prefabTypeOffset = ((_o.PrefabType == null) ? default(Offset<IFadeBackgroundUiPrefabBlackScreenWhiteText>) : IFadeBackgroundUiPrefabBlackScreenWhiteText.Pack(builder, _o.PrefabType));
		return CreateIFadeBackgroundUiPrefab(builder, _o.Type, prefabTypeOffset);
	}
}
