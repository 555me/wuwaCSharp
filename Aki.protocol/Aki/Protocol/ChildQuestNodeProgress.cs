using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChildQuestNodeProgress : IMessage<ChildQuestNodeProgress>, IMessage, IEquatable<ChildQuestNodeProgress>, IDeepCloneable<ChildQuestNodeProgress>, IBufferMessage
{
	public enum ProgressOneofCase
	{
		None,
		Kill,
		GetItem,
		MonsterCreator,
		UseItem,
		LevelPlayCount,
		Interact,
		CompleteInst,
		EntityStateList,
		GpuMonster
	}

	private UnknownFieldSet _unknownFields;

	public const int KillFieldNumber = 1;

	public const int GetItemFieldNumber = 2;

	public const int MonsterCreatorFieldNumber = 3;

	public const int UseItemFieldNumber = 4;

	public const int LevelPlayCountFieldNumber = 5;

	public const int InteractFieldNumber = 6;

	public const int CompleteInstFieldNumber = 7;

	public const int EntityStateListFieldNumber = 8;

	public const int GpuMonsterFieldNumber = 9;

	private object progress_;

	private ProgressOneofCase progressCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillProgress Kill
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.Kill)
			{
				return null;
			}
			return (KillProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.Kill : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetItemProgress GetItem
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.GetItem)
			{
				return null;
			}
			return (GetItemProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.GetItem : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgress MonsterCreator
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.MonsterCreator)
			{
				return null;
			}
			return (MonsterCreatorProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.MonsterCreator : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseItemProgress UseItem
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.UseItem)
			{
				return null;
			}
			return (UseItemProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.UseItem : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayCount
	{
		get
		{
			if (!HasLevelPlayCount)
			{
				return 0;
			}
			return (int)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ProgressOneofCase.LevelPlayCount;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLevelPlayCount => progressCase_ == ProgressOneofCase.LevelPlayCount;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InteractProgress Interact
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.Interact)
			{
				return null;
			}
			return (InteractProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.Interact : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CompleteInstProgress CompleteInst
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.CompleteInst)
			{
				return null;
			}
			return (CompleteInstProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.CompleteInst : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityStateProgress EntityStateList
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.EntityStateList)
			{
				return null;
			}
			return (EntityStateProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.EntityStateList : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuMonsterProgress GpuMonster
	{
		get
		{
			if (progressCase_ != ProgressOneofCase.GpuMonster)
			{
				return null;
			}
			return (GpuMonsterProgress)progress_;
		}
		set
		{
			progress_ = value;
			progressCase_ = ((value != null) ? ProgressOneofCase.GpuMonster : ProgressOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProgressOneofCase ProgressCase => progressCase_;

	public static ChildQuestNodeProgress Create()
	{
		return new ChildQuestNodeProgress();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeProgress()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeProgress(ChildQuestNodeProgress other)
		: this()
	{
		switch (other.ProgressCase)
		{
		case ProgressOneofCase.Kill:
			Kill = other.Kill.Clone();
			break;
		case ProgressOneofCase.GetItem:
			GetItem = other.GetItem.Clone();
			break;
		case ProgressOneofCase.MonsterCreator:
			MonsterCreator = other.MonsterCreator.Clone();
			break;
		case ProgressOneofCase.UseItem:
			UseItem = other.UseItem.Clone();
			break;
		case ProgressOneofCase.LevelPlayCount:
			LevelPlayCount = other.LevelPlayCount;
			break;
		case ProgressOneofCase.Interact:
			Interact = other.Interact.Clone();
			break;
		case ProgressOneofCase.CompleteInst:
			CompleteInst = other.CompleteInst.Clone();
			break;
		case ProgressOneofCase.EntityStateList:
			EntityStateList = other.EntityStateList.Clone();
			break;
		case ProgressOneofCase.GpuMonster:
			GpuMonster = other.GpuMonster.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeProgress Clone()
	{
		return new ChildQuestNodeProgress(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLevelPlayCount()
	{
		if (HasLevelPlayCount)
		{
			ClearProgress();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProgress()
	{
		progressCase_ = ProgressOneofCase.None;
		progress_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChildQuestNodeProgress);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChildQuestNodeProgress other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Kill, other.Kill))
		{
			return false;
		}
		if (!object.Equals(GetItem, other.GetItem))
		{
			return false;
		}
		if (!object.Equals(MonsterCreator, other.MonsterCreator))
		{
			return false;
		}
		if (!object.Equals(UseItem, other.UseItem))
		{
			return false;
		}
		if (LevelPlayCount != other.LevelPlayCount)
		{
			return false;
		}
		if (!object.Equals(Interact, other.Interact))
		{
			return false;
		}
		if (!object.Equals(CompleteInst, other.CompleteInst))
		{
			return false;
		}
		if (!object.Equals(EntityStateList, other.EntityStateList))
		{
			return false;
		}
		if (!object.Equals(GpuMonster, other.GpuMonster))
		{
			return false;
		}
		if (ProgressCase != other.ProgressCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (progressCase_ == ProgressOneofCase.Kill)
		{
			num ^= Kill.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.GetItem)
		{
			num ^= GetItem.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.MonsterCreator)
		{
			num ^= MonsterCreator.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.UseItem)
		{
			num ^= UseItem.GetHashCode();
		}
		if (HasLevelPlayCount)
		{
			num ^= LevelPlayCount.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.Interact)
		{
			num ^= Interact.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.CompleteInst)
		{
			num ^= CompleteInst.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.EntityStateList)
		{
			num ^= EntityStateList.GetHashCode();
		}
		if (progressCase_ == ProgressOneofCase.GpuMonster)
		{
			num ^= GpuMonster.GetHashCode();
		}
		num ^= (int)progressCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (progressCase_ == ProgressOneofCase.Kill)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Kill);
		}
		if (progressCase_ == ProgressOneofCase.GetItem)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GetItem);
		}
		if (progressCase_ == ProgressOneofCase.MonsterCreator)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MonsterCreator);
		}
		if (progressCase_ == ProgressOneofCase.UseItem)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)UseItem);
		}
		if (HasLevelPlayCount)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LevelPlayCount);
		}
		if (progressCase_ == ProgressOneofCase.Interact)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Interact);
		}
		if (progressCase_ == ProgressOneofCase.CompleteInst)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)CompleteInst);
		}
		if (progressCase_ == ProgressOneofCase.EntityStateList)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)EntityStateList);
		}
		if (progressCase_ == ProgressOneofCase.GpuMonster)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)GpuMonster);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (progressCase_ == ProgressOneofCase.Kill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Kill);
		}
		if (progressCase_ == ProgressOneofCase.GetItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GetItem);
		}
		if (progressCase_ == ProgressOneofCase.MonsterCreator)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterCreator);
		}
		if (progressCase_ == ProgressOneofCase.UseItem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseItem);
		}
		if (HasLevelPlayCount)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayCount);
		}
		if (progressCase_ == ProgressOneofCase.Interact)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Interact);
		}
		if (progressCase_ == ProgressOneofCase.CompleteInst)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CompleteInst);
		}
		if (progressCase_ == ProgressOneofCase.EntityStateList)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityStateList);
		}
		if (progressCase_ == ProgressOneofCase.GpuMonster)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GpuMonster);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChildQuestNodeProgress other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.ProgressCase)
		{
		case ProgressOneofCase.Kill:
			if (Kill == null)
			{
				Kill = new KillProgress();
			}
			Kill.MergeFrom(other.Kill);
			break;
		case ProgressOneofCase.GetItem:
			if (GetItem == null)
			{
				GetItem = new GetItemProgress();
			}
			GetItem.MergeFrom(other.GetItem);
			break;
		case ProgressOneofCase.MonsterCreator:
			if (MonsterCreator == null)
			{
				MonsterCreator = new MonsterCreatorProgress();
			}
			MonsterCreator.MergeFrom(other.MonsterCreator);
			break;
		case ProgressOneofCase.UseItem:
			if (UseItem == null)
			{
				UseItem = new UseItemProgress();
			}
			UseItem.MergeFrom(other.UseItem);
			break;
		case ProgressOneofCase.LevelPlayCount:
			LevelPlayCount = other.LevelPlayCount;
			break;
		case ProgressOneofCase.Interact:
			if (Interact == null)
			{
				Interact = new InteractProgress();
			}
			Interact.MergeFrom(other.Interact);
			break;
		case ProgressOneofCase.CompleteInst:
			if (CompleteInst == null)
			{
				CompleteInst = new CompleteInstProgress();
			}
			CompleteInst.MergeFrom(other.CompleteInst);
			break;
		case ProgressOneofCase.EntityStateList:
			if (EntityStateList == null)
			{
				EntityStateList = new EntityStateProgress();
			}
			EntityStateList.MergeFrom(other.EntityStateList);
			break;
		case ProgressOneofCase.GpuMonster:
			if (GpuMonster == null)
			{
				GpuMonster = new GpuMonsterProgress();
			}
			GpuMonster.MergeFrom(other.GpuMonster);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				KillProgress killProgress = new KillProgress();
				if (progressCase_ == ProgressOneofCase.Kill)
				{
					killProgress.MergeFrom(Kill);
				}
				input.ReadMessage((IMessage)(object)killProgress);
				Kill = killProgress;
				break;
			}
			case 18u:
			{
				GetItemProgress getItemProgress = new GetItemProgress();
				if (progressCase_ == ProgressOneofCase.GetItem)
				{
					getItemProgress.MergeFrom(GetItem);
				}
				input.ReadMessage((IMessage)(object)getItemProgress);
				GetItem = getItemProgress;
				break;
			}
			case 26u:
			{
				MonsterCreatorProgress monsterCreatorProgress = new MonsterCreatorProgress();
				if (progressCase_ == ProgressOneofCase.MonsterCreator)
				{
					monsterCreatorProgress.MergeFrom(MonsterCreator);
				}
				input.ReadMessage((IMessage)(object)monsterCreatorProgress);
				MonsterCreator = monsterCreatorProgress;
				break;
			}
			case 34u:
			{
				UseItemProgress useItemProgress = new UseItemProgress();
				if (progressCase_ == ProgressOneofCase.UseItem)
				{
					useItemProgress.MergeFrom(UseItem);
				}
				input.ReadMessage((IMessage)(object)useItemProgress);
				UseItem = useItemProgress;
				break;
			}
			case 40u:
				LevelPlayCount = input.ReadInt32();
				break;
			case 50u:
			{
				InteractProgress interactProgress = new InteractProgress();
				if (progressCase_ == ProgressOneofCase.Interact)
				{
					interactProgress.MergeFrom(Interact);
				}
				input.ReadMessage((IMessage)(object)interactProgress);
				Interact = interactProgress;
				break;
			}
			case 58u:
			{
				CompleteInstProgress completeInstProgress = new CompleteInstProgress();
				if (progressCase_ == ProgressOneofCase.CompleteInst)
				{
					completeInstProgress.MergeFrom(CompleteInst);
				}
				input.ReadMessage((IMessage)(object)completeInstProgress);
				CompleteInst = completeInstProgress;
				break;
			}
			case 66u:
			{
				EntityStateProgress entityStateProgress = new EntityStateProgress();
				if (progressCase_ == ProgressOneofCase.EntityStateList)
				{
					entityStateProgress.MergeFrom(EntityStateList);
				}
				input.ReadMessage((IMessage)(object)entityStateProgress);
				EntityStateList = entityStateProgress;
				break;
			}
			case 74u:
			{
				GpuMonsterProgress gpuMonsterProgress = new GpuMonsterProgress();
				if (progressCase_ == ProgressOneofCase.GpuMonster)
				{
					gpuMonsterProgress.MergeFrom(GpuMonster);
				}
				input.ReadMessage((IMessage)(object)gpuMonsterProgress);
				GpuMonster = gpuMonsterProgress;
				break;
			}
			}
		}
	}
}
