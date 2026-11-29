using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRDebugActionInfo : IMessage<FRDebugActionInfo>, IMessage, IEquatable<FRDebugActionInfo>, IDeepCloneable<FRDebugActionInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionIdFieldNumber = 1;

	private int actionId_;

	public const int TargetIncIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_targetIncId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> targetIncId_ = new RepeatedField<int>();

	public const int ExInfoFieldNumber = 3;

	private string exInfo_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionId
	{
		get
		{
			return actionId_;
		}
		set
		{
			actionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TargetIncId => targetIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ExInfo
	{
		get
		{
			return exInfo_;
		}
		set
		{
			exInfo_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static FRDebugActionInfo Create()
	{
		return new FRDebugActionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRDebugActionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRDebugActionInfo(FRDebugActionInfo other)
		: this()
	{
		actionId_ = other.actionId_;
		targetIncId_ = other.targetIncId_.Clone();
		exInfo_ = other.exInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRDebugActionInfo Clone()
	{
		return new FRDebugActionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRDebugActionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRDebugActionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionId != other.ActionId)
		{
			return false;
		}
		if (!targetIncId_.Equals(other.targetIncId_))
		{
			return false;
		}
		if (ExInfo != other.ExInfo)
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
		if (ActionId != 0)
		{
			num ^= ActionId.GetHashCode();
		}
		num ^= ((object)targetIncId_).GetHashCode();
		if (ExInfo.Length != 0)
		{
			num ^= ExInfo.GetHashCode();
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
		if (ActionId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActionId);
		}
		targetIncId_.WriteTo(ref output, _repeated_targetIncId_codec);
		if (ExInfo.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(ExInfo);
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
		if (ActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionId);
		}
		num += targetIncId_.CalculateSize(_repeated_targetIncId_codec);
		if (ExInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRDebugActionInfo other)
	{
		if (other != null)
		{
			if (other.ActionId != 0)
			{
				ActionId = other.ActionId;
			}
			targetIncId_.Add((IEnumerable<int>)other.targetIncId_);
			if (other.ExInfo.Length != 0)
			{
				ExInfo = other.ExInfo;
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
			case 8u:
				ActionId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				targetIncId_.AddEntriesFrom(ref input, _repeated_targetIncId_codec);
				break;
			case 26u:
				ExInfo = input.ReadString();
				break;
			}
		}
	}
}
