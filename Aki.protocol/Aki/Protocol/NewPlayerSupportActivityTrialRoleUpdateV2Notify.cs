using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewPlayerSupportActivityTrialRoleUpdateV2Notify)]
public sealed class NewPlayerSupportActivityTrialRoleUpdateV2Notify : IMessage<NewPlayerSupportActivityTrialRoleUpdateV2Notify>, IMessage, IEquatable<NewPlayerSupportActivityTrialRoleUpdateV2Notify>, IDeepCloneable<NewPlayerSupportActivityTrialRoleUpdateV2Notify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 9;

	private int activityId_;

	public const int TrialRoleIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_trialRoleId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> trialRoleId_ = new RepeatedField<int>();

	public const int CurUseRoleInfoFieldNumber = 2;

	private roleInfo curUseRoleInfo_;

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
	public RepeatedField<int> TrialRoleId => trialRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo CurUseRoleInfo
	{
		get
		{
			return curUseRoleInfo_;
		}
		set
		{
			curUseRoleInfo_ = value;
		}
	}

	public static NewPlayerSupportActivityTrialRoleUpdateV2Notify Create()
	{
		return new NewPlayerSupportActivityTrialRoleUpdateV2Notify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityTrialRoleUpdateV2Notify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityTrialRoleUpdateV2Notify(NewPlayerSupportActivityTrialRoleUpdateV2Notify other)
		: this()
	{
		activityId_ = other.activityId_;
		trialRoleId_ = other.trialRoleId_.Clone();
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityTrialRoleUpdateV2Notify Clone()
	{
		return new NewPlayerSupportActivityTrialRoleUpdateV2Notify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportActivityTrialRoleUpdateV2Notify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportActivityTrialRoleUpdateV2Notify other)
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
		if (!trialRoleId_.Equals(other.trialRoleId_))
		{
			return false;
		}
		if (!object.Equals(CurUseRoleInfo, other.CurUseRoleInfo))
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
		num ^= ((object)trialRoleId_).GetHashCode();
		if (curUseRoleInfo_ != null)
		{
			num ^= CurUseRoleInfo.GetHashCode();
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
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ActivityId);
		}
		trialRoleId_.WriteTo(ref output, _repeated_trialRoleId_codec);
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
		num += trialRoleId_.CalculateSize(_repeated_trialRoleId_codec);
		if (curUseRoleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurUseRoleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportActivityTrialRoleUpdateV2Notify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		trialRoleId_.Add((IEnumerable<int>)other.trialRoleId_);
		if (other.curUseRoleInfo_ != null)
		{
			if (curUseRoleInfo_ == null)
			{
				CurUseRoleInfo = new roleInfo();
			}
			CurUseRoleInfo.MergeFrom(other.CurUseRoleInfo);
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
			case 18u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			case 72u:
				ActivityId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				trialRoleId_.AddEntriesFrom(ref input, _repeated_trialRoleId_codec);
				break;
			}
		}
	}
}
