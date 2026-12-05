using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelCgLoadPrefab : IFlatbufferObject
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

	public string AnimationName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelCgLoadPrefab GetRootAsIVisualNovelCgLoadPrefab(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelCgLoadPrefab(_bb, default);
	}

	public static IVisualNovelCgLoadPrefab GetRootAsIVisualNovelCgLoadPrefab(ByteBuffer _bb, IVisualNovelCgLoadPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelCgLoadPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAnimationNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAnimationNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IVisualNovelCgLoadPrefab> CreateIVisualNovelCgLoadPrefab(FlatBufferBuilder builder, EVisualNovelCgType Type = EVisualNovelCgType.LoadPrefab, int PrefabId = 0, StringOffset AnimationNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAnimationName(builder, AnimationNameOffset);
		AddPrefabId(builder, PrefabId);
		AddType(builder, Type);
		return EndIVisualNovelCgLoadPrefab(builder);
	}

	public static void StartIVisualNovelCgLoadPrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelCgType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPrefabId(FlatBufferBuilder builder, int prefabId)
	{
		builder.AddInt(1, prefabId, 0);
	}

	public static void AddAnimationName(FlatBufferBuilder builder, StringOffset animationNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, animationNameOffset.Value, 0);
	}

	public static Offset<IVisualNovelCgLoadPrefab> EndIVisualNovelCgLoadPrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelCgLoadPrefab>(builder.EndTable());
	}

	public IVisualNovelCgLoadPrefabT UnPack()
	{
		IVisualNovelCgLoadPrefabT visualNovelCgLoadPrefabT = new IVisualNovelCgLoadPrefabT();
		UnPackTo(visualNovelCgLoadPrefabT);
		return visualNovelCgLoadPrefabT;
	}

	public void UnPackTo(IVisualNovelCgLoadPrefabT _o)
	{
		_o.Type = Type;
		_o.PrefabId = PrefabId;
		_o.AnimationName = AnimationName;
	}

	public static Offset<IVisualNovelCgLoadPrefab> Pack(FlatBufferBuilder builder, IVisualNovelCgLoadPrefabT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset animationNameOffset = ((_o.AnimationName == null) ? default(StringOffset) : builder.CreateString(_o.AnimationName));
		return CreateIVisualNovelCgLoadPrefab(builder, _o.Type, _o.PrefabId, animationNameOffset);
	}
}
