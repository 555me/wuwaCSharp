using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SwitchCharacterStateNotify)]
public sealed class SwitchCharacterStateNotify : IMessage<SwitchCharacterStateNotify>, IMessage, IEquatable<SwitchCharacterStateNotify>, IDeepCloneable<SwitchCharacterStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 4;

	private CombatCommon combatCommon_;

	public const int IdFieldNumber = 15;

	private long id_;

	public const int OldStateFieldNumber = 14;

	private EntityState oldState_;

	public const int NewStateFieldNumber = 6;

	private EntityState newState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityState OldState
	{
		get
		{
			return oldState_;
		}
		set
		{
			oldState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityState NewState
	{
		get
		{
			return newState_;
		}
		set
		{
			newState_ = value;
		}
	}

	public static SwitchCharacterStateNotify Create()
	{
		return new SwitchCharacterStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateNotify(SwitchCharacterStateNotify other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		id_ = other.id_;
		oldState_ = other.oldState_;
		newState_ = other.newState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SwitchCharacterStateNotify Clone()
	{
		return new SwitchCharacterStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SwitchCharacterStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SwitchCharacterStateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (OldState != other.OldState)
		{
			return false;
		}
		if (NewState != other.NewState)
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (OldState != EntityState.Default)
		{
			num ^= OldState.GetHashCode();
		}
		if (NewState != EntityState.Default)
		{
			num ^= NewState.GetHashCode();
		}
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
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (NewState != EntityState.Default)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)NewState);
		}
		if (OldState != EntityState.Default)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)OldState);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(Id);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (OldState != EntityState.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OldState);
		}
		if (NewState != EntityState.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SwitchCharacterStateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.OldState != EntityState.Default)
		{
			OldState = other.OldState;
		}
		if (other.NewState != EntityState.Default)
		{
			NewState = other.NewState;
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
			case 34u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 48u:
				NewState = (EntityState)input.ReadEnum();
				break;
			case 112u:
				OldState = (EntityState)input.ReadEnum();
				break;
			case 120u:
				Id = input.ReadInt64();
				break;
			}
		}
	}
}
