using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlaySpineAnimation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetSpineAnimation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetSpineAnimation.Play;
			}
			return (ESetSpineAnimation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPlaySpineAnimation GetRootAsIPlaySpineAnimation(ByteBuffer _bb)
	{
		return GetRootAsIPlaySpineAnimation(_bb, default);
	}

	public static IPlaySpineAnimation GetRootAsIPlaySpineAnimation(ByteBuffer _bb, IPlaySpineAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlaySpineAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPlaySpineAnimation> CreateIPlaySpineAnimation(FlatBufferBuilder builder, ESetSpineAnimation Type = ESetSpineAnimation.Play, StringOffset NameOffset = default(StringOffset), bool IsLoop = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddName(builder, NameOffset);
		AddIsLoop(builder, IsLoop);
		AddType(builder, Type);
		return EndIPlaySpineAnimation(builder);
	}

	public static void StartIPlaySpineAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESetSpineAnimation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(2, isLoop, false);
	}

	public static Offset<IPlaySpineAnimation> EndIPlaySpineAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlaySpineAnimation>(builder.EndTable());
	}

	public IPlaySpineAnimationT UnPack()
	{
		IPlaySpineAnimationT playSpineAnimationT = new IPlaySpineAnimationT();
		UnPackTo(playSpineAnimationT);
		return playSpineAnimationT;
	}

	public void UnPackTo(IPlaySpineAnimationT _o)
	{
		_o.Type = Type;
		_o.Name = Name;
		_o.IsLoop = IsLoop;
	}

	public static Offset<IPlaySpineAnimation> Pack(FlatBufferBuilder builder, IPlaySpineAnimationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateIPlaySpineAnimation(builder, _o.Type, nameOffset, _o.IsLoop);
	}
}
