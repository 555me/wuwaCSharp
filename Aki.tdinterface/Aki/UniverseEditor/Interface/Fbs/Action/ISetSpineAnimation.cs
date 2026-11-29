using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSpineAnimation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlaySpineAnimation? Config
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlaySpineAnimation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSpineAnimation GetRootAsISetSpineAnimation(ByteBuffer _bb)
	{
		return GetRootAsISetSpineAnimation(_bb, default);
	}

	public static ISetSpineAnimation GetRootAsISetSpineAnimation(ByteBuffer _bb, ISetSpineAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSpineAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetSpineAnimation> CreateISetSpineAnimation(FlatBufferBuilder builder, Offset<IPlaySpineAnimation> ConfigOffset = default(Offset<IPlaySpineAnimation>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddConfig(builder, ConfigOffset);
		return EndISetSpineAnimation(builder);
	}

	public static void StartISetSpineAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddConfig(FlatBufferBuilder builder, Offset<IPlaySpineAnimation> configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, configOffset.Value, 0);
	}

	public static Offset<ISetSpineAnimation> EndISetSpineAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSpineAnimation>(builder.EndTable());
	}

	public ISetSpineAnimationT UnPack()
	{
		ISetSpineAnimationT setSpineAnimationT = new ISetSpineAnimationT();
		UnPackTo(setSpineAnimationT);
		return setSpineAnimationT;
	}

	public void UnPackTo(ISetSpineAnimationT _o)
	{
		_o.Config = (Config.HasValue ? Config.Value.UnPack() : null);
	}

	public static Offset<ISetSpineAnimation> Pack(FlatBufferBuilder builder, ISetSpineAnimationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlaySpineAnimation> configOffset = ((_o.Config == null) ? default(Offset<IPlaySpineAnimation>) : IPlaySpineAnimation.Pack(builder, _o.Config));
		return CreateISetSpineAnimation(builder, configOffset);
	}
}
