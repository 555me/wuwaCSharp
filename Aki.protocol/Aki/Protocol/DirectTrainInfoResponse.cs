using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DirectTrainInfoResponse)]
public sealed class DirectTrainInfoResponse : IMessage<DirectTrainInfoResponse>, IMessage, IEquatable<DirectTrainInfoResponse>, IDeepCloneable<DirectTrainInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivitysFieldNumber = 1;

	private static readonly FieldCodec<ActivityData> _repeated_activitys_codec = FieldCodec.ForMessage<ActivityData>(10u, ActivityData.Parser);

	private readonly RepeatedField<ActivityData> activitys_ = new RepeatedField<ActivityData>();

	public const int MainActivityFieldNumber = 14;

	private ActivityData mainActivity_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityData> Activitys => activitys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityData MainActivity
	{
		get
		{
			return mainActivity_;
		}
		set
		{
			mainActivity_ = value;
		}
	}

	public static DirectTrainInfoResponse Create()
	{
		return new DirectTrainInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DirectTrainInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DirectTrainInfoResponse(DirectTrainInfoResponse other)
		: this()
	{
		activitys_ = other.activitys_.Clone();
		mainActivity_ = ((other.mainActivity_ != null) ? other.mainActivity_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DirectTrainInfoResponse Clone()
	{
		return new DirectTrainInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DirectTrainInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DirectTrainInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activitys_.Equals(other.activitys_))
		{
			return false;
		}
		if (!object.Equals(MainActivity, other.MainActivity))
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
		num ^= ((object)activitys_).GetHashCode();
		if (mainActivity_ != null)
		{
			num ^= MainActivity.GetHashCode();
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
		activitys_.WriteTo(ref output, _repeated_activitys_codec);
		if (mainActivity_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)MainActivity);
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
		num += activitys_.CalculateSize(_repeated_activitys_codec);
		if (mainActivity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MainActivity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DirectTrainInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		activitys_.Add((IEnumerable<ActivityData>)other.activitys_);
		if (other.mainActivity_ != null)
		{
			if (mainActivity_ == null)
			{
				MainActivity = new ActivityData();
			}
			MainActivity.MergeFrom(other.MainActivity);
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
				activitys_.AddEntriesFrom(ref input, _repeated_activitys_codec);
				break;
			case 114u:
				if (mainActivity_ == null)
				{
					MainActivity = new ActivityData();
				}
				input.ReadMessage((IMessage)(object)MainActivity);
				break;
			}
		}
	}
}
