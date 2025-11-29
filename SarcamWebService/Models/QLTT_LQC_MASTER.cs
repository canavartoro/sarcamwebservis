using SarcamWebService.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace SarcamWebService.Models
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "Uyum", Namespace = "", IsNullable = false)]
    public partial class LqcMaster
    {
        private int idField;
        /// <remarks/>
        public int Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        //private int createUserIdField;
        ///// <remarks/>
        //public int CreateUserId
        //{
        //    get
        //    {
        //        return this.createUserIdField;
        //    }
        //    set
        //    {
        //        this.createUserIdField = value;
        //    }
        //}

        /// <remarks/>
        //[System.Xml.Serialization.XmlIgnore]
        //public DateTime CreateDate { get; set; }

        ///// <remarks/>
        //[System.Xml.Serialization.XmlElement("CreateDate")]
        //public string CreateDateString
        //{
        //    get { return this.CreateDate.ToString("dd.MM.yyyy HH:mm:ss"); }
        //    set { this.CreateDate = StringUtil.ToDatetime(value); }
        //}

        private string branchCodeField;
        /// <remarks/>
        public string BranchCode
        {
            get
            {
                return this.branchCodeField;
            }
            set
            {
                this.branchCodeField = value;
            }
        }

        private string branchDescField;
        /// <remarks/>
        public string BranchDesc
        {
            get
            {
                return this.branchDescField;
            }
            set
            {
                this.branchDescField = value;
            }
        }

        private int branchIdField;
        /// <remarks/>
        public int BranchId
        {
            get
            {
                return this.branchIdField;
            }
            set
            {
                this.branchIdField = value;
            }
        }

        private decimal controlQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal ControlQty
        {
            get
            {
                return this.controlQtyField;
            }
            set
            {
                this.controlQtyField = value;
            }
        }

        [XmlElement(ElementName = "ControlQty")]
        public string ControlQtyString
        {
            get { return this.controlQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.controlQtyField = StringUtil.ToDecimal(value); }
        }

        private ControlType controlTypeField;
        [System.Xml.Serialization.XmlIgnore]
        public ControlType ControlType
        {
            get
            {
                return this.controlTypeField;
            }
            set
            {
                this.controlTypeField = value;
            }
        }

        [XmlElement(ElementName = "ControlType")]
        public string ControlTypeString
        {
            get { return this.controlTypeField.ToString(); }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Enum.TryParse<ControlType>(value, out controlTypeField);
                }
            }
        }

        private int controlUserIdField;
        /// <remarks/>
        public int ControlUserId
        {
            get
            {
                return this.controlUserIdField;
            }
            set
            {
                this.controlUserIdField = value;
            }
        }

        private string coCodeField;
        /// <remarks/>
        public string CoCode
        {
            get
            {
                return this.coCodeField;
            }
            set
            {
                this.coCodeField = value;
            }
        }

        private string coDescField;
        /// <remarks/>
        public string CoDesc
        {
            get
            {
                return this.coDescField;
            }
            set
            {
                this.coDescField = value;
            }
        }

        private int coIdField;
        /// <remarks/>
        public int CoId
        {
            get
            {
                return this.coIdField;
            }
            set
            {
                this.coIdField = value;
            }
        }

        private bool measurementOkField;
        /// <remarks/>
        public bool MeasurementOk
        {
            get
            {
                return this.measurementOkField;
            }
            set
            {
                this.measurementOkField = value;
            }
        }

        //private string description22Field;
        ///// <remarks/>
        //public string Description22
        //{
        //    get
        //    {
        //        return this.description22Field;
        //    }
        //    set
        //    {
        //        this.description22Field = value;
        //    }
        //}

        //private string description44Field;
        ///// <remarks/>
        //public string Description44
        //{
        //    get
        //    {
        //        return this.description44Field;
        //    }
        //    set
        //    {
        //        this.description44Field = value;
        //    }
        //}

        private string description4Field;
        /// <remarks/>
        public string Description4
        {
            get
            {
                return this.description4Field;
            }
            set
            {
                this.description4Field = value;
            }
        }

        private string docNoField;
        /// <remarks/>
        public string DocNo
        {
            get
            {
                return this.docNoField;
            }
            set
            {
                this.docNoField = value;
            }
        }

        private decimal humidityField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal Humidity
        {
            get
            {
                return this.humidityField;
            }
            set
            {
                this.humidityField = value;
            }
        }

        [XmlElement(ElementName = "Humidity")]
        public string HumidityString
        {
            get { return this.humidityField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.humidityField = StringUtil.ToDecimal(value); }
        }

        private string itemCodeField;
        /// <remarks/>
        public string ItemCode
        {
            get
            {
                return this.itemCodeField;
            }
            set
            {
                this.itemCodeField = value;
            }
        }

        private int itemIdField;
        /// <remarks/>
        public int ItemId
        {
            get
            {
                return this.itemIdField;
            }
            set
            {
                this.itemIdField = value;
            }
        }

        private string itemNameField;
        /// <remarks/>
        public string ItemName
        {
            get
            {
                return this.itemNameField;
            }
            set
            {
                this.itemNameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnore]
        public DateTime LqcDate { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("LqcDate")]
        public string LqcDateString
        {
            get { return this.LqcDate.ToString("dd.MM.yyyy HH:mm:ss"); }
            set { this.LqcDate = StringUtil.ToDatetime(value); }
        }

        private string lqcNoField;
        /// <remarks/>
        public string LqcNo
        {
            get
            {
                return this.lqcNoField;
            }
            set
            {
                this.lqcNoField = value;
            }
        }

        private LqcSource lqcSourceField;
        [System.Xml.Serialization.XmlIgnore]
        public LqcSource LqcSource
        {
            get
            {
                return this.lqcSourceField;
            }
            set
            {
                this.lqcSourceField = value;
            }
        }

        [XmlElement(ElementName = "LqcSource")]
        public string LqcSourceString
        {
            get { return this.lqcSourceField.ToString(); }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Enum.TryParse<LqcSource>(value, out lqcSourceField);
                }
            }
        }

        //private string operationCodeField;
        ///// <remarks/>
        //public string OperationCode
        //{
        //    get
        //    {
        //        return this.operationCodeField;
        //    }
        //    set
        //    {
        //        this.operationCodeField = value;
        //    }
        //}

        //private int operationIdField;
        ///// <remarks/>
        //public int OperationId
        //{
        //    get
        //    {
        //        return this.operationIdField;
        //    }
        //    set
        //    {
        //        this.operationIdField = value;
        //    }
        //}

        //private int sourceDIdField;
        ///// <remarks/>
        //public int SourceDId
        //{
        //    get
        //    {
        //        return this.sourceDIdField;
        //    }
        //    set
        //    {
        //        this.sourceDIdField = value;
        //    }
        //}

        //private int sourceMIdField;
        ///// <remarks/>
        //public int SourceMId
        //{
        //    get
        //    {
        //        return this.sourceMIdField;
        //    }
        //    set
        //    {
        //        this.sourceMIdField = value;
        //    }
        //}

        private decimal temperatureField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal Temperature
        {
            get
            {
                return this.temperatureField;
            }
            set
            {
                this.temperatureField = value;
            }
        }

        [XmlElement(ElementName = "Temperature")]
        public string TemperatureString
        {
            get { return this.temperatureField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.temperatureField = StringUtil.ToDecimal(value); }
        }

        private string unitCodeField;
        /// <remarks/>
        public string UnitCode
        {
            get
            {
                return this.unitCodeField;
            }
            set
            {
                this.unitCodeField = value;
            }
        }

        private int unitIdField;
        /// <remarks/>
        public int UnitId
        {
            get
            {
                return this.unitIdField;
            }
            set
            {
                this.unitIdField = value;
            }
        }

        private string nameField;
        /// <remarks/>
        public string Name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        private string surnameField;
        /// <remarks/>
        public string Surname
        {
            get
            {
                return this.surnameField;
            }
            set
            {
                this.surnameField = value;
            }
        }

        private bool useMan2Field;
        /// <remarks/>
        public bool UseMan2
        {
            get
            {
                return this.useMan2Field;
            }
            set
            {
                this.useMan2Field = value;
            }
        }

        private ActionState openCloseField;
        [System.Xml.Serialization.XmlIgnore]
        public ActionState OpenClose
        {
            get
            {
                return this.openCloseField;
            }
            set
            {
                this.openCloseField = value;
            }
        }

        [XmlElement(ElementName = "OpenClose")]
        public string OpenCloseString
        {
            get { return this.openCloseField.ToString(); }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    Enum.TryParse<ActionState>(value, out openCloseField);
                }
            }
        }

        private int bomMIdField;
        /// <remarks/>
        public int BomMId
        {
            get
            {
                return this.bomMIdField;
            }
            set
            {
                this.bomMIdField = value;
            }
        }

        private string alternativeNoField;
        /// <remarks/>
        public string AlternativeNo
        {
            get
            {
                return this.alternativeNoField;
            }
            set
            {
                this.alternativeNoField = value;
            }
        }

        private LqcDetail[] uyumDetailItemField;
        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("UyumDetailItem")]
        public LqcDetail[] UyumDetailItem
        {
            get
            {
                return this.uyumDetailItemField;
            }
            set
            {
                this.uyumDetailItemField = value;
            }
        }

        private string typeField = "QLT.LqcMaster, QLT";
        [XmlAttribute(AttributeName = "Type")]
        public string Type
        {
            get { return this.typeField; }
            set { this.typeField = value; }
        }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "Uyum", Namespace = "", IsNullable = false)]
    public partial class LqcMasterResult
    {
        private int idField;
        /// <remarks/>
        public int Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        private string typeField = "QLT.LqcMaster, QLT";
        [XmlAttribute(AttributeName = "Type")]
        public string Type
        {
            get { return this.typeField; }
            set { this.typeField = value; }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [XmlRoot(ElementName = "UyumDetailItem")]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LqcDetail
    {
        private int idField;
        /// <remarks/>
        public int Id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        private int createUserIdField;
        /// <remarks/>
        public int CreateUserId
        {
            get
            {
                return this.createUserIdField;
            }
            set
            {
                this.createUserIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnore]
        public DateTime CreateDate { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("CreateDate")]
        public string CreateDateString
        {
            get { return this.CreateDate.ToString("dd.MM.yyyy HH:mm:ss"); }
            set { this.CreateDate = StringUtil.ToDatetime(value); }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnore]
        public DateTime UpdateDate { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("UpdateDate")]
        public string UpdateDateString
        {
            get { return this.UpdateDate.ToString("dd.MM.yyyy HH:mm:ss"); }
            set { this.UpdateDate = StringUtil.ToDatetime(value); }
        }

        private int updateUserIdField;
        /// <remarks/>
        public int UpdateUserId
        {
            get
            {
                return this.updateUserIdField;
            }
            set
            {
                this.updateUserIdField = value;
            }
        }

        private int controlGroupIdField;
        /// <remarks/>
        public int ControlGroupId
        {
            get
            {
                return this.controlGroupIdField;
            }
            set
            {
                this.controlGroupIdField = value;
            }
        }

        private PointType pointTypeField;
        [System.Xml.Serialization.XmlIgnore]
        public PointType PointType
        {
            get { return pointTypeField; }
            set { pointTypeField = value; }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("PointType")]
        public string PointTypeString
        {
            get { return this.pointTypeField.ToString(); }
            set {; }
        }

        private string controlPointCodeField;
        /// <remarks/>
        public string ControlPointCode
        {
            get
            {
                return this.controlPointCodeField;
            }
            set
            {
                this.controlPointCodeField = value;
            }
        }

        private string controlPointDescField;
        /// <remarks/>
        public string ControlPointDesc
        {
            get
            {
                return this.controlPointDescField;
            }
            set
            {
                this.controlPointDescField = value;
            }
        }

        private int controlPointIdField;
        /// <remarks/>
        public int ControlPointId
        {
            get
            {
                return this.controlPointIdField;
            }
            set
            {
                this.controlPointIdField = value;
            }
        }

        private int docIdField;
        /// <remarks/>
        public int DocId
        {
            get
            {
                return this.docIdField;
            }
            set
            {
                this.docIdField = value;
            }
        }

        private string docRevNoField;
        /// <remarks/>
        public string DocRevNo
        {
            get
            {
                return this.docRevNoField;
            }
            set
            {
                this.docRevNoField = value;
            }
        }

        private int equipmentIdField;
        /// <remarks/>
        public int EquipmentId
        {
            get
            {
                return this.equipmentIdField;
            }
            set
            {
                this.equipmentIdField = value;
            }
        }

        private bool equipmentIdFieldSpecified;
        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool EquipmentIdSpecified
        {
            get
            {
                return this.equipmentIdFieldSpecified;
            }
            set
            {
                this.equipmentIdFieldSpecified = value;
            }
        }

        private string equipmentCodeField;
        /// <remarks/>
        public string EquipmentCode
        {
            get
            {
                return this.equipmentCodeField;
            }
            set
            {
                this.equipmentCodeField = value;
            }
        }

        private string equipmentDescField;
        /// <remarks/>
        public string EquipmentDesc
        {
            get
            {
                return this.equipmentDescField;
            }
            set
            {
                this.equipmentDescField = value;
            }
        }

        private int lqcMasterIdField;
        /// <remarks/>
        public int LqcMasterId
        {
            get
            {
                return this.lqcMasterIdField;
            }
            set
            {
                this.lqcMasterIdField = value;
            }
        }

        private decimal maxPointQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal MaxPointQty
        {
            get
            {
                return this.maxPointQtyField;
            }
            set
            {
                this.maxPointQtyField = value;
            }
        }

        [XmlElement(ElementName = "MaxPointQty")]
        public string MaxPointQtyString
        {
            get { return this.maxPointQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.maxPointQtyField = StringUtil.ToDecimal(value); }
        }

        private decimal maxPointTqtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal MaxPointTqty
        {
            get
            {
                return this.maxPointTqtyField;
            }
            set
            {
                this.maxPointTqtyField = value;
            }
        }

        [XmlElement(ElementName = "MaxPointTqty")]
        public string MaxPointTqtyString
        {
            get { return this.maxPointTqtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.maxPointTqtyField = StringUtil.ToDecimal(value); }
        }

        private decimal minPointQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal MinPointQty
        {
            get
            {
                return this.minPointQtyField;
            }
            set
            {
                this.minPointQtyField = value;
            }
        }

        [XmlElement(ElementName = "MinPointQty")]
        public string MinPointQtyString
        {
            get { return this.minPointQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.minPointQtyField = StringUtil.ToDecimal(value); }
        }

        private decimal minPointTqtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal MinPointTqty
        {
            get
            {
                return this.minPointTqtyField;
            }
            set
            {
                this.minPointTqtyField = value;
            }
        }

        [XmlElement(ElementName = "MinPointTqty")]
        public string MinPointTqtyString
        {
            get { return this.minPointTqtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.minPointTqtyField = StringUtil.ToDecimal(value); }
        }

        private decimal pointQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal PointQty
        {
            get
            {
                return this.pointQtyField;
            }
            set
            {
                this.pointQtyField = value;
            }
        }

        [XmlElement(ElementName = "PointQty")]
        public string PointQtyString
        {
            get { return this.pointQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.pointQtyField = StringUtil.ToDecimal(value); }
        }

        private int pointResultField;
        /// <remarks/>
        public int PointResult
        {
            get
            {
                return this.pointResultField;
            }
            set
            {
                this.pointResultField = value;
            }
        }

        private string sampleField;
        /// <remarks/>
        public string Sample
        {
            get
            {
                return this.sampleField;
            }
            set
            {
                this.sampleField = value;
            }
        }

        private int sampleNoField;
        /// <remarks/>
        public int SampleNo
        {
            get
            {
                return this.sampleNoField;
            }
            set
            {
                this.sampleNoField = value;
            }
        }

        private int pointDetailIdField;
        /// <remarks/>
        public int PointDetailId
        {
            get
            {
                return this.pointDetailIdField;
            }
            set
            {
                this.pointDetailIdField = value;
            }
        }

        private int pointDetailId2Field;
        /// <remarks/>
        public int PointDetailId2
        {
            get
            {
                return this.pointDetailId2Field;
            }
            set
            {
                this.pointDetailId2Field = value;
            }
        }

        //private bool pointDetailId2FieldSpecified;
        ///// <remarks/>
        //[System.Xml.Serialization.XmlIgnoreAttribute()]
        //public bool PointDetailId2Specified
        //{
        //    get
        //    {
        //        return this.pointDetailId2FieldSpecified;
        //    }
        //    set
        //    {
        //        this.pointDetailId2FieldSpecified = value;
        //    }
        //}

        //private string pointDetailCode2Field;
        ///// <remarks/>
        //public string PointDetailCode2
        //{
        //    get
        //    {
        //        return this.pointDetailCode2Field;
        //    }
        //    set
        //    {
        //        this.pointDetailCode2Field = value;
        //    }
        //}

        //private string pointDetailDesc2Field;
        ///// <remarks/>
        //public string PointDetailDesc2
        //{
        //    get
        //    {
        //        return this.pointDetailDesc2Field;
        //    }
        //    set
        //    {
        //        this.pointDetailDesc2Field = value;
        //    }
        //}

        private int unitIdField;
        /// <remarks/>
        public int UnitId
        {
            get
            {
                return this.unitIdField;
            }
            set
            {
                this.unitIdField = value;
            }
        }


        //private string unitCodeField;
        ///// <remarks/>
        //public string UnitCode
        //{
        //    get
        //    {
        //        return this.unitCodeField;
        //    }
        //    set
        //    {
        //        this.unitCodeField = value;
        //    }
        //}

        private decimal nominalPointQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal NominalPointQty
        {
            get
            {
                return this.nominalPointQtyField;
            }
            set
            {
                this.nominalPointQtyField = value;
            }
        }

        [XmlElement(ElementName = "NominalPointQty")]
        public string NominalPointQtyString
        {
            get { return this.nominalPointQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.nominalPointQtyField = StringUtil.ToDecimal(value); }
        }

        private decimal utoleranceQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal UtoleranceQty
        {
            get
            {
                return this.utoleranceQtyField;
            }
            set
            {
                this.utoleranceQtyField = value;
            }
        }

        [XmlElement(ElementName = "UtoleranceQty")]
        public string UtoleranceQtyString
        {
            get { return this.utoleranceQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.utoleranceQtyField = StringUtil.ToDecimal(value); }
        }

        private decimal dtoleranceQtyField;
        [System.Xml.Serialization.XmlIgnore]
        public decimal DtoleranceQty
        {
            get
            {
                return this.dtoleranceQtyField;
            }
            set
            {
                this.dtoleranceQtyField = value;
            }
        }

        [XmlElement(ElementName = "DtoleranceQty")]
        public string DtoleranceQtyString
        {
            get { return this.dtoleranceQtyField.ToString(StringUtil.DECIMAL_STRING_FORMAT); }
            set { this.dtoleranceQtyField = StringUtil.ToDecimal(value); }
        }

        private int lineNoField;
        /// <remarks/>
        public int LineNo
        {
            get
            {
                return this.lineNoField;
            }
            set
            {
                this.lineNoField = value;
            }
        }

        private string detailPropertyField = "LqcDCollection";
        [XmlAttribute(AttributeName = "DetailProperty")]
        public string DetailProperty
        {
            get { return this.detailPropertyField; }
            set { this.detailPropertyField = value; }
        }

        private int modifiedField;
        /// <remarks/>
        public int Modified
        {
            get
            {
                return this.modifiedField;
            }
            set
            {
                this.modifiedField = value;
            }
        }
    }

    public enum ControlType
    {
        SıkıKontrol = 1,
        NormalKontrol = 2,
        GevşekKontrol = 3
    }

    public enum LqcSource
    {
        Üretim = 1,
        Stok = 2,
        İrsaliye = 3,
        SevkEmri = 4
    }

    public enum PointType
    {
        Nitel = 1,
        Nicel = 2

    }

    public enum ActionState
    {
        Açık = 1,
        Kapalı = 2
    }
}