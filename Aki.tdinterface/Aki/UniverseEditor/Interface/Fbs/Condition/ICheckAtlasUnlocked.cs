using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckAtlasUnlocked : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUnlockAtlasSystemOptionV2 AtlasType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TUnlockAtlasSystemOptionV2.NONE;
			}
			return (TUnlockAtlasSystemOptionV2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Unlocked
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckAtlasUnlocked GetRootAsICheckAtlasUnlocked(ByteBuffer _bb)
	{
		return GetRootAsICheckAtlasUnlocked(_bb, default);
	}

	public static ICheckAtlasUnlocked GetRootAsICheckAtlasUnlocked(ByteBuffer _bb, ICheckAtlasUnlocked obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckAtlasUnlocked __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Atlas<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUnlockGeographicalAtlasV2 AtlasAsIUnlockGeographicalAtlasV2()
	{
		return this.Atlas<IUnlockGeographicalAtlasV2>().Value;
	}

	public IUnlockNounAtlasV2 AtlasAsIUnlockNounAtlasV2()
	{
		return this.Atlas<IUnlockNounAtlasV2>().Value;
	}

	public IUnlockPanoramaAtlasV2 AtlasAsIUnlockPanoramaAtlasV2()
	{
		return this.Atlas<IUnlockPanoramaAtlasV2>().Value;
	}

	public IUnlockPlotPhotoAtlasV2 AtlasAsIUnlockPlotPhotoAtlasV2()
	{
		return this.Atlas<IUnlockPlotPhotoAtlasV2>().Value;
	}

	public static Offset<ICheckAtlasUnlocked> CreateICheckAtlasUnlocked(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TUnlockAtlasSystemOptionV2 Atlas_type = TUnlockAtlasSystemOptionV2.NONE, int AtlasOffset = 0, bool Unlocked = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAtlas(builder, AtlasOffset);
		AddUnlocked(builder, Unlocked);
		AddAtlasType(builder, Atlas_type);
		AddType(builder, Type);
		return EndICheckAtlasUnlocked(builder);
	}

	public static void StartICheckAtlasUnlocked(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAtlasType(FlatBufferBuilder builder, TUnlockAtlasSystemOptionV2 atlasType)
	{
		builder.AddByte(1, (byte)atlasType, (byte)0);
	}

	public static void AddAtlas(FlatBufferBuilder builder, int atlasOffset)
	{
		builder.AddOffset(2, atlasOffset, 0);
	}

	public static void AddUnlocked(FlatBufferBuilder builder, bool unlocked)
	{
		builder.AddBool(3, unlocked, false);
	}

	public static Offset<ICheckAtlasUnlocked> EndICheckAtlasUnlocked(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckAtlasUnlocked>(builder.EndTable());
	}

	public ICheckAtlasUnlockedT UnPack()
	{
		ICheckAtlasUnlockedT checkAtlasUnlockedT = new ICheckAtlasUnlockedT();
		UnPackTo(checkAtlasUnlockedT);
		return checkAtlasUnlockedT;
	}

	public void UnPackTo(ICheckAtlasUnlockedT _o)
	{
		_o.Type = Type;
		_o.Atlas = new TUnlockAtlasSystemOptionV2Union();
		_o.Atlas.Type = AtlasType;
		switch (AtlasType)
		{
		case TUnlockAtlasSystemOptionV2.IUnlockGeographicalAtlasV2:
			_o.Atlas.Value = (this.Atlas<IUnlockGeographicalAtlasV2>().HasValue ? this.Atlas<IUnlockGeographicalAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockNounAtlasV2:
			_o.Atlas.Value = (this.Atlas<IUnlockNounAtlasV2>().HasValue ? this.Atlas<IUnlockNounAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockPanoramaAtlasV2:
			_o.Atlas.Value = (this.Atlas<IUnlockPanoramaAtlasV2>().HasValue ? this.Atlas<IUnlockPanoramaAtlasV2>().Value.UnPack() : null);
			break;
		case TUnlockAtlasSystemOptionV2.IUnlockPlotPhotoAtlasV2:
			_o.Atlas.Value = (this.Atlas<IUnlockPlotPhotoAtlasV2>().HasValue ? this.Atlas<IUnlockPlotPhotoAtlasV2>().Value.UnPack() : null);
			break;
		}
		_o.Unlocked = Unlocked;
	}

	public static Offset<ICheckAtlasUnlocked> Pack(FlatBufferBuilder builder, ICheckAtlasUnlockedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TUnlockAtlasSystemOptionV2 atlas_type = ((_o.Atlas != null) ? _o.Atlas.Type : TUnlockAtlasSystemOptionV2.NONE);
		int atlasOffset = ((_o.Atlas != null) ? TUnlockAtlasSystemOptionV2Union.Pack(builder, _o.Atlas) : 0);
		return CreateICheckAtlasUnlocked(builder, _o.Type, atlas_type, atlasOffset, _o.Unlocked);
	}
}
