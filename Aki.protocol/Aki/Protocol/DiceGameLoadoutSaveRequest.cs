using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameLoadoutSaveRequest)]
public sealed class DiceGameLoadoutSaveRequest : IMessage<DiceGameLoadoutSaveRequest>, IMessage, IEquatable<DiceGameLoadoutSaveRequest>, IDeepCloneable<DiceGameLoadoutSaveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 9;

	private int activityId_;

	public const int LoadoutIndexFieldNumber = 4;

	private int loadoutIndex_;

	public const int LoadoutFieldNumber = 8;

	private DiceGameLoadout loadout_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoadoutIndex
	{
		get
		{
			return loadoutIndex_;
		}
		set
		{
			loadoutIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadout Loadout
	{
		get
		{
			return loadout_;
		}
		set
		{
			loadout_ = value;
		}
	}

	public static DiceGameLoadoutSaveRequest Create()
	{
		return new DiceGameLoadoutSaveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadoutSaveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadoutSaveRequest(DiceGameLoadoutSaveRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		loadoutIndex_ = other.loadoutIndex_;
		loadout_ = ((other.loadout_ != null) ? other.loadout_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadoutSaveRequest Clone()
	{
		return new DiceGameLoadoutSaveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameLoadoutSaveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameLoadoutSaveRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (LoadoutIndex != other.LoadoutIndex)
		{
			return false;
		}
		if (!object.Equals(Loadout, other.Loadout))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LoadoutIndex != 0)
		{
			num ^= LoadoutIndex.GetHashCode();
		}
		if (loadout_ != null)
		{
			num ^= Loadout.GetHashCode();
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
		if (LoadoutIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(LoadoutIndex);
		}
		if (loadout_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Loadout);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LoadoutIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadoutIndex);
		}
		if (loadout_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Loadout);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameLoadoutSaveRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.LoadoutIndex != 0)
		{
			LoadoutIndex = other.LoadoutIndex;
		}
		if (other.loadout_ != null)
		{
			if (loadout_ == null)
			{
				Loadout = new DiceGameLoadout();
			}
			Loadout.MergeFrom(other.Loadout);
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
			case 32u:
				LoadoutIndex = input.ReadInt32();
				break;
			case 66u:
				if (loadout_ == null)
				{
					Loadout = new DiceGameLoadout();
				}
				input.ReadMessage((IMessage)(object)Loadout);
				break;
			case 72u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
