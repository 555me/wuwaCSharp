using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ResetBabelTowerLevelRequest)]
public sealed class ResetBabelTowerLevelRequest : IMessage<ResetBabelTowerLevelRequest>, IMessage, IEquatable<ResetBabelTowerLevelRequest>, IDeepCloneable<ResetBabelTowerLevelRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BabelTowerLevelIdFieldNumber = 12;

	private int babelTowerLevelId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BabelTowerLevelId
	{
		get
		{
			return babelTowerLevelId_;
		}
		set
		{
			babelTowerLevelId_ = value;
		}
	}

	public static ResetBabelTowerLevelRequest Create()
	{
		return new ResetBabelTowerLevelRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetBabelTowerLevelRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetBabelTowerLevelRequest(ResetBabelTowerLevelRequest other)
		: this()
	{
		babelTowerLevelId_ = other.babelTowerLevelId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetBabelTowerLevelRequest Clone()
	{
		return new ResetBabelTowerLevelRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ResetBabelTowerLevelRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ResetBabelTowerLevelRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BabelTowerLevelId != other.BabelTowerLevelId)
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
		if (BabelTowerLevelId != 0)
		{
			num ^= BabelTowerLevelId.GetHashCode();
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
		if (BabelTowerLevelId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(BabelTowerLevelId);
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
		if (BabelTowerLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BabelTowerLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ResetBabelTowerLevelRequest other)
	{
		if (other != null)
		{
			if (other.BabelTowerLevelId != 0)
			{
				BabelTowerLevelId = other.BabelTowerLevelId;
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
			if (num != 96)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				BabelTowerLevelId = input.ReadInt32();
			}
		}
	}
}
