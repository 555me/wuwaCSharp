using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.H5CircumFluenceActivityDataNotify)]
public sealed class H5CircumFluenceActivityDataNotify : IMessage<H5CircumFluenceActivityDataNotify>, IMessage, IEquatable<H5CircumFluenceActivityDataNotify>, IDeepCloneable<H5CircumFluenceActivityDataNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityDataFieldNumber = 11;

	private H5CircumFluenceActivityData activityData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityData ActivityData
	{
		get
		{
			return activityData_;
		}
		set
		{
			activityData_ = value;
		}
	}

	public static H5CircumFluenceActivityDataNotify Create()
	{
		return new H5CircumFluenceActivityDataNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityDataNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityDataNotify(H5CircumFluenceActivityDataNotify other)
		: this()
	{
		activityData_ = ((other.activityData_ != null) ? other.activityData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityDataNotify Clone()
	{
		return new H5CircumFluenceActivityDataNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as H5CircumFluenceActivityDataNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(H5CircumFluenceActivityDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityData, other.ActivityData))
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
		if (activityData_ != null)
		{
			num ^= ActivityData.GetHashCode();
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
		if (activityData_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ActivityData);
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
		if (activityData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(H5CircumFluenceActivityDataNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityData_ != null)
		{
			if (activityData_ == null)
			{
				ActivityData = new H5CircumFluenceActivityData();
			}
			ActivityData.MergeFrom(other.ActivityData);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (activityData_ == null)
			{
				ActivityData = new H5CircumFluenceActivityData();
			}
			input.ReadMessage((IMessage)(object)ActivityData);
		}
	}
}
