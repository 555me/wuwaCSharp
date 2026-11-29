using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrPb : IMessage<InfrPb>, IMessage, IEquatable<InfrPb>, IDeepCloneable<InfrPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FireInfoFieldNumber = 1;

	private InfrFirePb fireInfo_;

	public const int RoadInfoFieldNumber = 2;

	private InfrRoadPb roadInfo_;

	public const int LibraryInfoFieldNumber = 3;

	private InfrLibraryPb libraryInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrFirePb FireInfo
	{
		get
		{
			return fireInfo_;
		}
		set
		{
			fireInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrRoadPb RoadInfo
	{
		get
		{
			return roadInfo_;
		}
		set
		{
			roadInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrLibraryPb LibraryInfo
	{
		get
		{
			return libraryInfo_;
		}
		set
		{
			libraryInfo_ = value;
		}
	}

	public static InfrPb Create()
	{
		return new InfrPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrPb(InfrPb other)
		: this()
	{
		fireInfo_ = ((other.fireInfo_ != null) ? other.fireInfo_.Clone() : null);
		roadInfo_ = ((other.roadInfo_ != null) ? other.roadInfo_.Clone() : null);
		libraryInfo_ = ((other.libraryInfo_ != null) ? other.libraryInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrPb Clone()
	{
		return new InfrPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FireInfo, other.FireInfo))
		{
			return false;
		}
		if (!object.Equals(RoadInfo, other.RoadInfo))
		{
			return false;
		}
		if (!object.Equals(LibraryInfo, other.LibraryInfo))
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
		if (fireInfo_ != null)
		{
			num ^= FireInfo.GetHashCode();
		}
		if (roadInfo_ != null)
		{
			num ^= RoadInfo.GetHashCode();
		}
		if (libraryInfo_ != null)
		{
			num ^= LibraryInfo.GetHashCode();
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
		if (fireInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FireInfo);
		}
		if (roadInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RoadInfo);
		}
		if (libraryInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)LibraryInfo);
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
		if (fireInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FireInfo);
		}
		if (roadInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoadInfo);
		}
		if (libraryInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LibraryInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.fireInfo_ != null)
		{
			if (fireInfo_ == null)
			{
				FireInfo = new InfrFirePb();
			}
			FireInfo.MergeFrom(other.FireInfo);
		}
		if (other.roadInfo_ != null)
		{
			if (roadInfo_ == null)
			{
				RoadInfo = new InfrRoadPb();
			}
			RoadInfo.MergeFrom(other.RoadInfo);
		}
		if (other.libraryInfo_ != null)
		{
			if (libraryInfo_ == null)
			{
				LibraryInfo = new InfrLibraryPb();
			}
			LibraryInfo.MergeFrom(other.LibraryInfo);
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
				if (fireInfo_ == null)
				{
					FireInfo = new InfrFirePb();
				}
				input.ReadMessage((IMessage)(object)FireInfo);
				break;
			case 18u:
				if (roadInfo_ == null)
				{
					RoadInfo = new InfrRoadPb();
				}
				input.ReadMessage((IMessage)(object)RoadInfo);
				break;
			case 26u:
				if (libraryInfo_ == null)
				{
					LibraryInfo = new InfrLibraryPb();
				}
				input.ReadMessage((IMessage)(object)LibraryInfo);
				break;
			}
		}
	}
}
