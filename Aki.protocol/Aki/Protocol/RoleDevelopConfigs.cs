using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleDevelopConfigs : IMessage<RoleDevelopConfigs>, IMessage, IEquatable<RoleDevelopConfigs>, IDeepCloneable<RoleDevelopConfigs>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DevPropsListFieldNumber = 1;

	private static readonly FieldCodec<RoleDevPropsConfig> _repeated_devPropsList_codec = FieldCodec.ForMessage<RoleDevPropsConfig>(10u, RoleDevPropsConfig.Parser);

	private readonly RepeatedField<RoleDevPropsConfig> devPropsList_ = new RepeatedField<RoleDevPropsConfig>();

	public const int DevTargetRoleFieldNumber = 2;

	private int devTargetRole_;

	public const int DevPropsProjectListFieldNumber = 3;

	private static readonly FieldCodec<RoleDevPropsProjectConfig> _repeated_devPropsProjectList_codec = FieldCodec.ForMessage<RoleDevPropsProjectConfig>(26u, RoleDevPropsProjectConfig.Parser);

	private readonly RepeatedField<RoleDevPropsProjectConfig> devPropsProjectList_ = new RepeatedField<RoleDevPropsProjectConfig>();

	public const int VersionFieldNumber = 4;

	private string version_ = "";

	public const int DevTargetPlanIdFieldNumber = 5;

	private int devTargetPlanId_;

	public const int DevTargetFirstPhantomIdFieldNumber = 6;

	private int devTargetFirstPhantomId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleDevPropsConfig> DevPropsList => devPropsList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevTargetRole
	{
		get
		{
			return devTargetRole_;
		}
		set
		{
			devTargetRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleDevPropsProjectConfig> DevPropsProjectList => devPropsProjectList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevTargetPlanId
	{
		get
		{
			return devTargetPlanId_;
		}
		set
		{
			devTargetPlanId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DevTargetFirstPhantomId
	{
		get
		{
			return devTargetFirstPhantomId_;
		}
		set
		{
			devTargetFirstPhantomId_ = value;
		}
	}

	public static RoleDevelopConfigs Create()
	{
		return new RoleDevelopConfigs();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevelopConfigs()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevelopConfigs(RoleDevelopConfigs other)
		: this()
	{
		devPropsList_ = other.devPropsList_.Clone();
		devTargetRole_ = other.devTargetRole_;
		devPropsProjectList_ = other.devPropsProjectList_.Clone();
		version_ = other.version_;
		devTargetPlanId_ = other.devTargetPlanId_;
		devTargetFirstPhantomId_ = other.devTargetFirstPhantomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevelopConfigs Clone()
	{
		return new RoleDevelopConfigs(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleDevelopConfigs);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleDevelopConfigs other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!devPropsList_.Equals(other.devPropsList_))
		{
			return false;
		}
		if (DevTargetRole != other.DevTargetRole)
		{
			return false;
		}
		if (!devPropsProjectList_.Equals(other.devPropsProjectList_))
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (DevTargetPlanId != other.DevTargetPlanId)
		{
			return false;
		}
		if (DevTargetFirstPhantomId != other.DevTargetFirstPhantomId)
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
		num ^= ((object)devPropsList_).GetHashCode();
		if (DevTargetRole != 0)
		{
			num ^= DevTargetRole.GetHashCode();
		}
		num ^= ((object)devPropsProjectList_).GetHashCode();
		if (Version.Length != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (DevTargetPlanId != 0)
		{
			num ^= DevTargetPlanId.GetHashCode();
		}
		if (DevTargetFirstPhantomId != 0)
		{
			num ^= DevTargetFirstPhantomId.GetHashCode();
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
		devPropsList_.WriteTo(ref output, _repeated_devPropsList_codec);
		if (DevTargetRole != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DevTargetRole);
		}
		devPropsProjectList_.WriteTo(ref output, _repeated_devPropsProjectList_codec);
		if (Version.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Version);
		}
		if (DevTargetPlanId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(DevTargetPlanId);
		}
		if (DevTargetFirstPhantomId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(DevTargetFirstPhantomId);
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
		num += devPropsList_.CalculateSize(_repeated_devPropsList_codec);
		if (DevTargetRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DevTargetRole);
		}
		num += devPropsProjectList_.CalculateSize(_repeated_devPropsProjectList_codec);
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		if (DevTargetPlanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DevTargetPlanId);
		}
		if (DevTargetFirstPhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DevTargetFirstPhantomId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleDevelopConfigs other)
	{
		if (other != null)
		{
			devPropsList_.Add((IEnumerable<RoleDevPropsConfig>)other.devPropsList_);
			if (other.DevTargetRole != 0)
			{
				DevTargetRole = other.DevTargetRole;
			}
			devPropsProjectList_.Add((IEnumerable<RoleDevPropsProjectConfig>)other.devPropsProjectList_);
			if (other.Version.Length != 0)
			{
				Version = other.Version;
			}
			if (other.DevTargetPlanId != 0)
			{
				DevTargetPlanId = other.DevTargetPlanId;
			}
			if (other.DevTargetFirstPhantomId != 0)
			{
				DevTargetFirstPhantomId = other.DevTargetFirstPhantomId;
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
			case 10u:
				devPropsList_.AddEntriesFrom(ref input, _repeated_devPropsList_codec);
				break;
			case 16u:
				DevTargetRole = input.ReadInt32();
				break;
			case 26u:
				devPropsProjectList_.AddEntriesFrom(ref input, _repeated_devPropsProjectList_codec);
				break;
			case 34u:
				Version = input.ReadString();
				break;
			case 40u:
				DevTargetPlanId = input.ReadInt32();
				break;
			case 48u:
				DevTargetFirstPhantomId = input.ReadInt32();
				break;
			}
		}
	}
}
