using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace TestEntity.Module.BusinessObjects
{
    [DefaultClassOptions]
    public class WorkStation(Session session) : BaseObject(session)
    {
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            Active = true;
        }

        bool active;
        string name;
        string code;
        Facility facility;

        [Association("Facility-WorkStations")]
        public Facility Facility
        {
            get => facility;
            set => SetPropertyValue(nameof(Facility), ref facility, value);
        }

        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Code
        {
            get => code;
            set => SetPropertyValue(nameof(Code), ref code, value);
        }

        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Name
        {
            get => name;
            set => SetPropertyValue(nameof(Name), ref name, value);
        }

        public bool Active
        {
            get => active;
            set => SetPropertyValue(nameof(Active), ref active, value);
        }

        [Association("WorkStation-OperationWorkStations"), VisibleInDetailView(false)]
        public XPCollection<OperationWorkStation> OperationWorkStations
        {
            get
            {
                return GetCollection<OperationWorkStation>(nameof(OperationWorkStations));
            }
        }
    }
}