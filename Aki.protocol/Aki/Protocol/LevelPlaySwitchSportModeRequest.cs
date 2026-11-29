using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LevelPlaySwitchSportModeRequest)]
public sealed class LevelPlaySwitchSportModeRequest : IMessage<LevelPlaySwitchSportModeRequest>, IMessage, IEquatable<LevelPlaySwitchSportModeRequest>, IDeepCloneable<LevelPlaySwitchSportModeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OldSportModeFieldNumber = 11;

	private ELevelPlaySportMode oldSportMode_;

	public const int NewSportModeFieldNumber = 4;

	private ELevelPlaySportMode newSportMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELevelPlaySportMode OldSportMode
	{
		get
		{
			return oldSportMode_;
		}
		set
		{
			oldSportMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELevelPlaySportMode NewSportMode
	{
		get
		{
			return newSportMode_;
		}
		set
		{
			newSportMode_ = value;
		}
	}

	public static LevelPlaySwitchSportModeRequest Create()
	{
		return new LevelPlaySwitchSportModeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlaySwitchSportModeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlaySwitchSportModeRequest(LevelPlaySwitchSportModeRequest other)
		: this()
	{
		oldSportMode_ = other.oldSportMode_;
		newSportMode_ = other.newSportMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlaySwitchSportModeRequest Clone()
	{
		return new LevelPlaySwitchSportModeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlaySwitchSportModeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlaySwitchSportModeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OldSportMode != other.OldSportMode)
		{
			return false;
		}
		if (NewSportMode != other.NewSportMode)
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
		if (OldSportMode != ELevelPlaySportMode.None)
		{
			num ^= OldSportMode.GetHashCode();
		}
		if (NewSportMode != ELevelPlaySportMode.None)
		{
			num ^= NewSportMode.GetHashCode();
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
		if (NewSportMode != ELevelPlaySportMode.None)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)NewSportMode);
		}
		if (OldSportMode != ELevelPlaySportMode.None)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)OldSportMode);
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
		if (OldSportMode != ELevelPlaySportMode.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OldSportMode);
		}
		if (NewSportMode != ELevelPlaySportMode.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewSportMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlaySwitchSportModeRequest other)
	{
		if (other != null)
		{
			if (other.OldSportMode != ELevelPlaySportMode.None)
			{
				OldSportMode = other.OldSportMode;
			}
			if (other.NewSportMode != ELevelPlaySportMode.None)
			{
				NewSportMode = other.NewSportMode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				NewSportMode = (ELevelPlaySportMode)input.ReadEnum();
				break;
			case 88u:
				OldSportMode = (ELevelPlaySportMode)input.ReadEnum();
				break;
			}
		}
	}
}
