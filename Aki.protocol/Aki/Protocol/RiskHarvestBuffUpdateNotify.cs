using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RiskHarvestBuffUpdateNotify)]
public sealed class RiskHarvestBuffUpdateNotify : IMessage<RiskHarvestBuffUpdateNotify>, IMessage, IEquatable<RiskHarvestBuffUpdateNotify>, IDeepCloneable<RiskHarvestBuffUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ArtifactInfoFieldNumber = 15;

	private RiskHarvestInstArtifactInfo artifactInfo_;

	public const int AddBuffGroupsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_addBuffGroups_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> addBuffGroups_ = new RepeatedField<int>();

	public const int RemoveBuffGroupsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_removeBuffGroups_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> removeBuffGroups_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestInstArtifactInfo ArtifactInfo
	{
		get
		{
			return artifactInfo_;
		}
		set
		{
			artifactInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AddBuffGroups => addBuffGroups_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveBuffGroups => removeBuffGroups_;

	public static RiskHarvestBuffUpdateNotify Create()
	{
		return new RiskHarvestBuffUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestBuffUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestBuffUpdateNotify(RiskHarvestBuffUpdateNotify other)
		: this()
	{
		artifactInfo_ = ((other.artifactInfo_ != null) ? other.artifactInfo_.Clone() : null);
		addBuffGroups_ = other.addBuffGroups_.Clone();
		removeBuffGroups_ = other.removeBuffGroups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestBuffUpdateNotify Clone()
	{
		return new RiskHarvestBuffUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RiskHarvestBuffUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RiskHarvestBuffUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ArtifactInfo, other.ArtifactInfo))
		{
			return false;
		}
		if (!addBuffGroups_.Equals(other.addBuffGroups_))
		{
			return false;
		}
		if (!removeBuffGroups_.Equals(other.removeBuffGroups_))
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
		if (artifactInfo_ != null)
		{
			num ^= ArtifactInfo.GetHashCode();
		}
		num ^= ((object)addBuffGroups_).GetHashCode();
		num ^= ((object)removeBuffGroups_).GetHashCode();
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
		addBuffGroups_.WriteTo(ref output, _repeated_addBuffGroups_codec);
		removeBuffGroups_.WriteTo(ref output, _repeated_removeBuffGroups_codec);
		if (artifactInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)ArtifactInfo);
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
		if (artifactInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ArtifactInfo);
		}
		num += addBuffGroups_.CalculateSize(_repeated_addBuffGroups_codec);
		num += removeBuffGroups_.CalculateSize(_repeated_removeBuffGroups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RiskHarvestBuffUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.artifactInfo_ != null)
		{
			if (artifactInfo_ == null)
			{
				ArtifactInfo = new RiskHarvestInstArtifactInfo();
			}
			ArtifactInfo.MergeFrom(other.ArtifactInfo);
		}
		addBuffGroups_.Add((IEnumerable<int>)other.addBuffGroups_);
		removeBuffGroups_.Add((IEnumerable<int>)other.removeBuffGroups_);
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
			case 80u:
			case 82u:
				addBuffGroups_.AddEntriesFrom(ref input, _repeated_addBuffGroups_codec);
				break;
			case 96u:
			case 98u:
				removeBuffGroups_.AddEntriesFrom(ref input, _repeated_removeBuffGroups_codec);
				break;
			case 122u:
				if (artifactInfo_ == null)
				{
					ArtifactInfo = new RiskHarvestInstArtifactInfo();
				}
				input.ReadMessage((IMessage)(object)ArtifactInfo);
				break;
			}
		}
	}
}
