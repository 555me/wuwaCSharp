using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShowViewOp : IMessage<ShowViewOp>, IMessage, IEquatable<ShowViewOp>, IDeepCloneable<ShowViewOp>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		GridTakeView = 1,
		AddRoleView = 2,
		RoleBuffUnlockView = 4,
		InstResultView = 5,
		RoleBondInfoView = 7,
		AddTokenView = 8
	}

	private UnknownFieldSet _unknownFields;

	public const int ShowViewTypeFieldNumber = 1000;

	private ShowViewType showViewType_;

	public const int GridTakeViewFieldNumber = 1;

	public const int AddRoleViewFieldNumber = 2;

	public const int RoleBuffUnlockViewFieldNumber = 4;

	public const int InstResultViewFieldNumber = 5;

	public const int RoleBondInfoViewFieldNumber = 7;

	public const int AddTokenViewFieldNumber = 8;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowViewType ShowViewType
	{
		get
		{
			return showViewType_;
		}
		set
		{
			showViewType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridTakeView GridTakeView
	{
		get
		{
			if (dataCase_ != DataOneofCase.GridTakeView)
			{
				return null;
			}
			return (GridTakeView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GridTakeView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddRoleView AddRoleView
	{
		get
		{
			if (dataCase_ != DataOneofCase.AddRoleView)
			{
				return null;
			}
			return (AddRoleView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AddRoleView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBuffUnlockView RoleBuffUnlockView
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleBuffUnlockView)
			{
				return null;
			}
			return (RoleBuffUnlockView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleBuffUnlockView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstResultView InstResultView
	{
		get
		{
			if (dataCase_ != DataOneofCase.InstResultView)
			{
				return null;
			}
			return (InstResultView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.InstResultView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBondInfoView RoleBondInfoView
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleBondInfoView)
			{
				return null;
			}
			return (RoleBondInfoView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleBondInfoView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddTokenView AddTokenView
	{
		get
		{
			if (dataCase_ != DataOneofCase.AddTokenView)
			{
				return null;
			}
			return (AddTokenView)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AddTokenView : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static ShowViewOp Create()
	{
		return new ShowViewOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowViewOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowViewOp(ShowViewOp other)
		: this()
	{
		showViewType_ = other.showViewType_;
		switch (other.DataCase)
		{
		case DataOneofCase.GridTakeView:
			GridTakeView = other.GridTakeView.Clone();
			break;
		case DataOneofCase.AddRoleView:
			AddRoleView = other.AddRoleView.Clone();
			break;
		case DataOneofCase.RoleBuffUnlockView:
			RoleBuffUnlockView = other.RoleBuffUnlockView.Clone();
			break;
		case DataOneofCase.InstResultView:
			InstResultView = other.InstResultView.Clone();
			break;
		case DataOneofCase.RoleBondInfoView:
			RoleBondInfoView = other.RoleBondInfoView.Clone();
			break;
		case DataOneofCase.AddTokenView:
			AddTokenView = other.AddTokenView.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowViewOp Clone()
	{
		return new ShowViewOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShowViewOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShowViewOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShowViewType != other.ShowViewType)
		{
			return false;
		}
		if (!object.Equals(GridTakeView, other.GridTakeView))
		{
			return false;
		}
		if (!object.Equals(AddRoleView, other.AddRoleView))
		{
			return false;
		}
		if (!object.Equals(RoleBuffUnlockView, other.RoleBuffUnlockView))
		{
			return false;
		}
		if (!object.Equals(InstResultView, other.InstResultView))
		{
			return false;
		}
		if (!object.Equals(RoleBondInfoView, other.RoleBondInfoView))
		{
			return false;
		}
		if (!object.Equals(AddTokenView, other.AddTokenView))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (ShowViewType != ShowViewType.None)
		{
			num ^= ShowViewType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GridTakeView)
		{
			num ^= GridTakeView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AddRoleView)
		{
			num ^= AddRoleView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleBuffUnlockView)
		{
			num ^= RoleBuffUnlockView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.InstResultView)
		{
			num ^= InstResultView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleBondInfoView)
		{
			num ^= RoleBondInfoView.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AddTokenView)
		{
			num ^= AddTokenView.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.GridTakeView)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GridTakeView);
		}
		if (dataCase_ == DataOneofCase.AddRoleView)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)AddRoleView);
		}
		if (dataCase_ == DataOneofCase.RoleBuffUnlockView)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RoleBuffUnlockView);
		}
		if (dataCase_ == DataOneofCase.InstResultView)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)InstResultView);
		}
		if (dataCase_ == DataOneofCase.RoleBondInfoView)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RoleBondInfoView);
		}
		if (dataCase_ == DataOneofCase.AddTokenView)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)AddTokenView);
		}
		if (ShowViewType != ShowViewType.None)
		{
			output.WriteRawTag((byte)192, (byte)62);
			output.WriteEnum((int)ShowViewType);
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
		if (ShowViewType != ShowViewType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ShowViewType);
		}
		if (dataCase_ == DataOneofCase.GridTakeView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridTakeView);
		}
		if (dataCase_ == DataOneofCase.AddRoleView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddRoleView);
		}
		if (dataCase_ == DataOneofCase.RoleBuffUnlockView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleBuffUnlockView);
		}
		if (dataCase_ == DataOneofCase.InstResultView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InstResultView);
		}
		if (dataCase_ == DataOneofCase.RoleBondInfoView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleBondInfoView);
		}
		if (dataCase_ == DataOneofCase.AddTokenView)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddTokenView);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShowViewOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ShowViewType != ShowViewType.None)
		{
			ShowViewType = other.ShowViewType;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.GridTakeView:
			if (GridTakeView == null)
			{
				GridTakeView = new GridTakeView();
			}
			GridTakeView.MergeFrom(other.GridTakeView);
			break;
		case DataOneofCase.AddRoleView:
			if (AddRoleView == null)
			{
				AddRoleView = new AddRoleView();
			}
			AddRoleView.MergeFrom(other.AddRoleView);
			break;
		case DataOneofCase.RoleBuffUnlockView:
			if (RoleBuffUnlockView == null)
			{
				RoleBuffUnlockView = new RoleBuffUnlockView();
			}
			RoleBuffUnlockView.MergeFrom(other.RoleBuffUnlockView);
			break;
		case DataOneofCase.InstResultView:
			if (InstResultView == null)
			{
				InstResultView = new InstResultView();
			}
			InstResultView.MergeFrom(other.InstResultView);
			break;
		case DataOneofCase.RoleBondInfoView:
			if (RoleBondInfoView == null)
			{
				RoleBondInfoView = new RoleBondInfoView();
			}
			RoleBondInfoView.MergeFrom(other.RoleBondInfoView);
			break;
		case DataOneofCase.AddTokenView:
			if (AddTokenView == null)
			{
				AddTokenView = new AddTokenView();
			}
			AddTokenView.MergeFrom(other.AddTokenView);
			break;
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
			{
				GridTakeView gridTakeView = new GridTakeView();
				if (dataCase_ == DataOneofCase.GridTakeView)
				{
					gridTakeView.MergeFrom(GridTakeView);
				}
				input.ReadMessage((IMessage)(object)gridTakeView);
				GridTakeView = gridTakeView;
				break;
			}
			case 18u:
			{
				AddRoleView addRoleView = new AddRoleView();
				if (dataCase_ == DataOneofCase.AddRoleView)
				{
					addRoleView.MergeFrom(AddRoleView);
				}
				input.ReadMessage((IMessage)(object)addRoleView);
				AddRoleView = addRoleView;
				break;
			}
			case 34u:
			{
				RoleBuffUnlockView roleBuffUnlockView = new RoleBuffUnlockView();
				if (dataCase_ == DataOneofCase.RoleBuffUnlockView)
				{
					roleBuffUnlockView.MergeFrom(RoleBuffUnlockView);
				}
				input.ReadMessage((IMessage)(object)roleBuffUnlockView);
				RoleBuffUnlockView = roleBuffUnlockView;
				break;
			}
			case 42u:
			{
				InstResultView instResultView = new InstResultView();
				if (dataCase_ == DataOneofCase.InstResultView)
				{
					instResultView.MergeFrom(InstResultView);
				}
				input.ReadMessage((IMessage)(object)instResultView);
				InstResultView = instResultView;
				break;
			}
			case 58u:
			{
				RoleBondInfoView roleBondInfoView = new RoleBondInfoView();
				if (dataCase_ == DataOneofCase.RoleBondInfoView)
				{
					roleBondInfoView.MergeFrom(RoleBondInfoView);
				}
				input.ReadMessage((IMessage)(object)roleBondInfoView);
				RoleBondInfoView = roleBondInfoView;
				break;
			}
			case 66u:
			{
				AddTokenView addTokenView = new AddTokenView();
				if (dataCase_ == DataOneofCase.AddTokenView)
				{
					addTokenView.MergeFrom(AddTokenView);
				}
				input.ReadMessage((IMessage)(object)addTokenView);
				AddTokenView = addTokenView;
				break;
			}
			case 8000u:
				ShowViewType = (ShowViewType)input.ReadEnum();
				break;
			}
		}
	}
}
