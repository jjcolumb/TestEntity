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
    public class OperationWorkStation : BaseObject
    {
        public OperationWorkStation(Session session) : base(session)
        {

        }

        Operation operation;
        WorkStation workStation;

        [Association("Operation-OperationWorkStations"), VisibleInDetailView(false)]
        public Operation Operation
        {
            get => operation;
            set => SetPropertyValue(nameof(Operation), ref operation, value);
        }

        [Association("WorkStation-OperationWorkStations")]
        [DataSourceProperty(nameof(AvailableWorkStations))]
        public WorkStation WorkStation
        {
            get => workStation;
            set => SetPropertyValue(nameof(WorkStation), ref workStation, value);
        }

        // Computed property to provide filtered WorkStations
        [Browsable(false)]
        public XPCollection<WorkStation> AvailableWorkStations
        {
            get
            {
                if (Operation?.Facility == null)
                    return new XPCollection<WorkStation>(Session);

                return new XPCollection<WorkStation>(Session,
                    CriteriaOperator.Parse("Facility = ? AND Active = ?",
                        Operation.Facility, true));
            }
        }
    }
}