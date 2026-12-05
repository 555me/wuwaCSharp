using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiMonsterMember : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IPosAndRot? RelativeTransform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGroupAiMonsterMemberActionTagAttach? ActionTagAttach
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGroupAiMonsterMemberActionTagAttach).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupAiMonsterMember GetRootAsIGroupAiMonsterMember(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiMonsterMember(_bb, default);
	}

	public static IGroupAiMonsterMember GetRootAsIGroupAiMonsterMember(ByteBuffer _bb, IGroupAiMonsterMember obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiMonsterMember __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupAiMonsterMember> CreateIGroupAiMonsterMember(FlatBufferBuilder builder, int EntityId = 0, Offset<IPosAndRot> RelativeTransformOffset = default(Offset<IPosAndRot>), Offset<IGroupAiMonsterMemberActionTagAttach> ActionTagAttachOffset = default(Offset<IGroupAiMonsterMemberActionTagAttach>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddActionTagAttach(builder, ActionTagAttachOffset);
		AddRelativeTransform(builder, RelativeTransformOffset);
		AddEntityId(builder, EntityId);
		return EndIGroupAiMonsterMember(builder);
	}

	public static void StartIGroupAiMonsterMember(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddRelativeTransform(FlatBufferBuilder builder, Offset<IPosAndRot> relativeTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, relativeTransformOffset.Value, 0);
	}

	public static void AddActionTagAttach(FlatBufferBuilder builder, Offset<IGroupAiMonsterMemberActionTagAttach> actionTagAttachOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actionTagAttachOffset.Value, 0);
	}

	public static Offset<IGroupAiMonsterMember> EndIGroupAiMonsterMember(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiMonsterMember>(builder.EndTable());
	}

	public IGroupAiMonsterMemberT UnPack()
	{
		IGroupAiMonsterMemberT groupAiMonsterMemberT = new IGroupAiMonsterMemberT();
		UnPackTo(groupAiMonsterMemberT);
		return groupAiMonsterMemberT;
	}

	public void UnPackTo(IGroupAiMonsterMemberT _o)
	{
		_o.EntityId = EntityId;
		_o.RelativeTransform = (RelativeTransform.HasValue ? RelativeTransform.Value.UnPack() : null);
		_o.ActionTagAttach = (ActionTagAttach.HasValue ? ActionTagAttach.Value.UnPack() : null);
	}

	public static Offset<IGroupAiMonsterMember> Pack(FlatBufferBuilder builder, IGroupAiMonsterMemberT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosAndRot> relativeTransformOffset = ((_o.RelativeTransform == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.RelativeTransform));
		Offset<IGroupAiMonsterMemberActionTagAttach> actionTagAttachOffset = ((_o.ActionTagAttach == null) ? default(Offset<IGroupAiMonsterMemberActionTagAttach>) : IGroupAiMonsterMemberActionTagAttach.Pack(builder, _o.ActionTagAttach));
		return CreateIGroupAiMonsterMember(builder, _o.EntityId, relativeTransformOffset, actionTagAttachOffset);
	}
}
