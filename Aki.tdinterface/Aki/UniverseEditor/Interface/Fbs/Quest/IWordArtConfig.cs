using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWordArtConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public INumberWordArtEffectiveTargetType? EffectiveTarget
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(INumberWordArtEffectiveTargetType).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWordArtDefaultResourceType? Resource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWordArtDefaultResourceType).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWordArtConfig GetRootAsIWordArtConfig(ByteBuffer _bb)
	{
		return GetRootAsIWordArtConfig(_bb, default);
	}

	public static IWordArtConfig GetRootAsIWordArtConfig(ByteBuffer _bb, IWordArtConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWordArtConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWordArtConfig> CreateIWordArtConfig(FlatBufferBuilder builder, Offset<INumberWordArtEffectiveTargetType> EffectiveTargetOffset = default(Offset<INumberWordArtEffectiveTargetType>), Offset<IWordArtDefaultResourceType> ResourceOffset = default(Offset<IWordArtDefaultResourceType>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddResource(builder, ResourceOffset);
		AddEffectiveTarget(builder, EffectiveTargetOffset);
		return EndIWordArtConfig(builder);
	}

	public static void StartIWordArtConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEffectiveTarget(FlatBufferBuilder builder, Offset<INumberWordArtEffectiveTargetType> effectiveTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectiveTargetOffset.Value, 0);
	}

	public static void AddResource(FlatBufferBuilder builder, Offset<IWordArtDefaultResourceType> resourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, resourceOffset.Value, 0);
	}

	public static Offset<IWordArtConfig> EndIWordArtConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWordArtConfig>(builder.EndTable());
	}

	public IWordArtConfigT UnPack()
	{
		IWordArtConfigT wordArtConfigT = new IWordArtConfigT();
		UnPackTo(wordArtConfigT);
		return wordArtConfigT;
	}

	public void UnPackTo(IWordArtConfigT _o)
	{
		_o.EffectiveTarget = (EffectiveTarget.HasValue ? EffectiveTarget.Value.UnPack() : null);
		_o.Resource = (Resource.HasValue ? Resource.Value.UnPack() : null);
	}

	public static Offset<IWordArtConfig> Pack(FlatBufferBuilder builder, IWordArtConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<INumberWordArtEffectiveTargetType> effectiveTargetOffset = ((_o.EffectiveTarget == null) ? default(Offset<INumberWordArtEffectiveTargetType>) : INumberWordArtEffectiveTargetType.Pack(builder, _o.EffectiveTarget));
		Offset<IWordArtDefaultResourceType> resourceOffset = ((_o.Resource == null) ? default(Offset<IWordArtDefaultResourceType>) : IWordArtDefaultResourceType.Pack(builder, _o.Resource));
		return CreateIWordArtConfig(builder, effectiveTargetOffset, resourceOffset);
	}
}
