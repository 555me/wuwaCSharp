using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ExploreEntityTraceRequest)]
public sealed class ExploreEntityTraceRequest : IMessage<ExploreEntityTraceRequest>, IMessage, IEquatable<ExploreEntityTraceRequest>, IDeepCloneable<ExploreEntityTraceRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ExploratoryDegreeFieldNumber = 1;

	private int exploratoryDegree_;

	public const int AreaIdFieldNumber = 13;

	private int areaId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploratoryDegree
	{
		get
		{
			return exploratoryDegree_;
		}
		set
		{
			exploratoryDegree_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	public static ExploreEntityTraceRequest Create()
	{
		return new ExploreEntityTraceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreEntityTraceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreEntityTraceRequest(ExploreEntityTraceRequest other)
		: this()
	{
		exploratoryDegree_ = other.exploratoryDegree_;
		areaId_ = other.areaId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreEntityTraceRequest Clone()
	{
		return new ExploreEntityTraceRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreEntityTraceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreEntityTraceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExploratoryDegree != other.ExploratoryDegree)
		{
			return false;
		}
		if (AreaId != other.AreaId)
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
		if (ExploratoryDegree != 0)
		{
			num ^= ExploratoryDegree.GetHashCode();
		}
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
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
		if (ExploratoryDegree != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ExploratoryDegree);
		}
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AreaId);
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
		if (ExploratoryDegree != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploratoryDegree);
		}
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreEntityTraceRequest other)
	{
		if (other != null)
		{
			if (other.ExploratoryDegree != 0)
			{
				ExploratoryDegree = other.ExploratoryDegree;
			}
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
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
				ExploratoryDegree = input.ReadInt32();
				break;
			case 104u:
				AreaId = input.ReadInt32();
				break;
			}
		}
	}
}
