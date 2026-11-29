using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FREvolveUpdateAction : IMessage<FREvolveUpdateAction>, IMessage, IEquatable<FREvolveUpdateAction>, IDeepCloneable<FREvolveUpdateAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetIncIdFieldNumber = 1;

	private int targetIncId_;

	public const int NewDataFieldNumber = 2;

	private FREvolveData newData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetIncId
	{
		get
		{
			return targetIncId_;
		}
		set
		{
			targetIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveData NewData
	{
		get
		{
			return newData_;
		}
		set
		{
			newData_ = value;
		}
	}

	public static FREvolveUpdateAction Create()
	{
		return new FREvolveUpdateAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveUpdateAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveUpdateAction(FREvolveUpdateAction other)
		: this()
	{
		targetIncId_ = other.targetIncId_;
		newData_ = ((other.newData_ != null) ? other.newData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FREvolveUpdateAction Clone()
	{
		return new FREvolveUpdateAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FREvolveUpdateAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FREvolveUpdateAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetIncId != other.TargetIncId)
		{
			return false;
		}
		if (!object.Equals(NewData, other.NewData))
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
		if (TargetIncId != 0)
		{
			num ^= TargetIncId.GetHashCode();
		}
		if (newData_ != null)
		{
			num ^= NewData.GetHashCode();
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
		if (TargetIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetIncId);
		}
		if (newData_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NewData);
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
		if (TargetIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetIncId);
		}
		if (newData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FREvolveUpdateAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetIncId != 0)
		{
			TargetIncId = other.TargetIncId;
		}
		if (other.newData_ != null)
		{
			if (newData_ == null)
			{
				NewData = new FREvolveData();
			}
			NewData.MergeFrom(other.NewData);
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
			case 8u:
				TargetIncId = input.ReadInt32();
				break;
			case 18u:
				if (newData_ == null)
				{
					NewData = new FREvolveData();
				}
				input.ReadMessage((IMessage)(object)NewData);
				break;
			}
		}
	}
}
