using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IQuickHackComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? IconOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SkillsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EQuickHackAutoCloseType AutoClose
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EQuickHackAutoCloseType.OnSkillSelected;
			}
			return (EQuickHackAutoCloseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuickHackLinkEffect? LinkEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IQuickHackLinkEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuickHackComponent GetRootAsIQuickHackComponent(ByteBuffer _bb)
	{
		return GetRootAsIQuickHackComponent(_bb, default);
	}

	public static IQuickHackComponent GetRootAsIQuickHackComponent(ByteBuffer _bb, IQuickHackComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuickHackComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuickHackSkill? Skills(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IQuickHackSkill).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuickHackComponent> CreateIQuickHackComponent(FlatBufferBuilder builder, bool Disabled = false, float Time = 0f, Offset<IVectorInfo> IconOffsetOffset = default(Offset<IVectorInfo>), VectorOffset SkillsOffset = default(VectorOffset), EQuickHackAutoCloseType AutoClose = EQuickHackAutoCloseType.OnSkillSelected, Offset<IQuickHackLinkEffect> LinkEffectOffset = default(Offset<IQuickHackLinkEffect>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddLinkEffect(builder, LinkEffectOffset);
		AddSkills(builder, SkillsOffset);
		AddIconOffset(builder, IconOffsetOffset);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		AddAutoClose(builder, AutoClose);
		AddDisabled(builder, Disabled);
		return EndIQuickHackComponent(builder);
	}

	public static void StartIQuickHackComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(1, time, 0.0);
	}

	public static void AddIconOffset(FlatBufferBuilder builder, Offset<IVectorInfo> iconOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, iconOffsetOffset.Value, 0);
	}

	public static void AddSkills(FlatBufferBuilder builder, VectorOffset skillsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, skillsOffset.Value, 0);
	}

	public static VectorOffset CreateSkillsVector(FlatBufferBuilder builder, Offset<IQuickHackSkill>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSkillsVectorBlock(FlatBufferBuilder builder, Offset<IQuickHackSkill>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQuickHackSkill>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSkillsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQuickHackSkill>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQuickHackSkill>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSkillsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQuickHackSkill>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSkillsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAutoClose(FlatBufferBuilder builder, EQuickHackAutoCloseType autoClose)
	{
		builder.AddByte(4, (byte)autoClose, (byte)0);
	}

	public static void AddLinkEffect(FlatBufferBuilder builder, Offset<IQuickHackLinkEffect> linkEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, linkEffectOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IQuickHackComponent> EndIQuickHackComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuickHackComponent>(builder.EndTable());
	}

	public IQuickHackComponentT UnPack()
	{
		IQuickHackComponentT quickHackComponentT = new IQuickHackComponentT();
		UnPackTo(quickHackComponentT);
		return quickHackComponentT;
	}

	public void UnPackTo(IQuickHackComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Time = Time;
		_o.IconOffset = (IconOffset.HasValue ? IconOffset.Value.UnPack() : null);
		_o.Skills = new List<IQuickHackSkillT>();
		for (int i = 0; i < SkillsLength; i++)
		{
			_o.Skills.Add(Skills(i).HasValue ? Skills(i).Value.UnPack() : null);
		}
		_o.AutoClose = AutoClose;
		_o.LinkEffect = (LinkEffect.HasValue ? LinkEffect.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IQuickHackComponent> Pack(FlatBufferBuilder builder, IQuickHackComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> iconOffsetOffset = ((_o.IconOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.IconOffset));
		VectorOffset skillsOffset = default;
		if (_o.Skills != null)
		{
			Offset<IQuickHackSkill>[] array = new Offset<IQuickHackSkill>[_o.Skills.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQuickHackSkill.Pack(builder, _o.Skills[i]);
			}
			skillsOffset = CreateSkillsVector(builder, array);
		}
		Offset<IQuickHackLinkEffect> linkEffectOffset = ((_o.LinkEffect == null) ? default(Offset<IQuickHackLinkEffect>) : IQuickHackLinkEffect.Pack(builder, _o.LinkEffect));
		return CreateIQuickHackComponent(builder, _o.Disabled, _o.Time, iconOffsetOffset, skillsOffset, _o.AutoClose, linkEffectOffset, _o.NullMask);
	}
}
