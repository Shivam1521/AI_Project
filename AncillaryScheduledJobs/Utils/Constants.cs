using NOAR.INFRA.Enums;
using NOAR.INFRA.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AncillaryScheduledJobs.Utils
{
    public class Constants
    {
        public static readonly string SignUpRemovalDaysKey = "SignUpRemovalAfterInDays";
        public static readonly string RegistrationRenewalReminderDaysKey = "RegistrationRenewalReminderInDays";
        public static readonly string RegistrationRenewalFeesKey = "REGISTRATION_RENEWAL_FEES";
        public static readonly string FIELD_ID = "Id";
        public static readonly string FIELD_APPLICANT_ID = "ApplicantId";
        public static readonly string FIELD_UPLOAD_FOR_ID = "UploadForId";
        public static readonly string FIELD_AUTO_APPROVAL_DATE = "AutoApprovalDate";
        public static readonly string FIELD_DISCREPENCY_VALID_UPTO = "DiscrepencyValidUpto";
        public static readonly string FIELD_STATUS = "Status";
        public static readonly string FIELD_APPROVAL_STATUS = "ApprovalStatus";
        public static readonly string FIELD_REJECTION_STATUS = "RejectionStatus";
        public static readonly string FIELD_REVIEWED_STATUS = "ReviewedStatus";
        public static readonly string FIELD_CREATED_ON = "CreatedOn";
        public static readonly string FIELD_EXPIRY_DATE = "ExpiryDate";
        public static readonly string FIELD_NOC_DETAILS_ID = "NOCID";
        public static readonly string PaymentDueDateKey = "PaymentDueDate";
        public static readonly string PaymentReminderKey = "PaymentReminder";
        public static readonly string PaymentDefaulterDaysKey = "PaymentDefaulterDate";
        public static readonly string NOCApprovalReminderDaysKey = "NOCApprovalReminder";
        public static readonly string FIELD_DUE_DATE = "DueDateER";
        public static readonly string FIELD_DUE_DATE_WR = "DueDateWR";
        public static readonly string FIELD_DUE_DATE_NR = "DueDateNR";
        public static readonly string FIELD_DUE_DATE_SR = "DueDateSR";
        public static readonly string FIELD_DUE_DATE_NER = "DueDateNER";
        public static readonly string FIELD_APPROVAL_NUMBER = "ApprovalNo";
        public static readonly string FIELD_FROM_DATE = "fromDate";
        public static readonly string FIELD_TO_DATE = "ToDate";
        public static readonly string FIELD_TRADER_NAME = "TraderName";
        public static readonly string FIELD_SELLER_NAME = "SellerName";
        public static readonly string FIELD_BUYER_NAME = "BuyerName";
        public static readonly string FIELD_MW = "MW";
        public static readonly string FIELD_LAST_PULL_DATE = "LastPullDate";
        public static readonly string FIELD_CREATED_BY = "CreatedBy";
        public static readonly string FIELD_REGION_ID = "RegionId";
        public static readonly string FIELD_CONTRACT_TYPE = "ContractType";

        public static readonly string EVNT_CUMM = "EVNT_CUMM";
        public static readonly string POWER_SYSTEMS_NLDC_ADVANCE_IN_BANK = "380201-Receipt of STOA Advance in Bank";
        public static readonly string INTEREST_RECEIVED_IN_BANK = "380201-Intt Received in Bank";
        public static readonly string TDS_STOA = "752403-TDS deducted by party on STOA Advance";
        public static readonly string STOA_ADVANCES_FROM_CUSTOMERS = "830101-Receipt of STOA Advance+TDS";
        public static readonly string DEBTORS_STOA = "720207-Receipt of Interest on delayed payment by applicant";
        public static readonly string EVNT_NLDC_DSBR = "EVNT_NLDC_DSBR";
        public static readonly string EVNT_NLDC_DSBR_DEBIT = "732078-Transfer of amount to region for disbursement of CTU/ STU/ SLDC charges/Refund";
        public static readonly string EVNT_NLDC_DSBR_CREDIT = "380201-Transfer of amount to region for disbursement of CTU/ STU/ SLDC charges/Refund";
        public static readonly string EVNT_INT = "EVNT_INT";
        public static readonly string EVNT_INT_CREDIT = "40203-Booking of intrest income";
        public static readonly string EVNT_INT_DEBIT = "720207-Booking of intrest income";
        public static readonly string EVNT_STOA_ADJST = "EVNT_STOA_ADJST";
        public static readonly string PAYMENT_TO_CTU = "830104-Payment to CTU";
        public static readonly string PAYMENT_TO_STU = "830103-Payment to STU";
        public static readonly string PAYMENT_TO_SLDC = "830102-Payment to SLDC";
        public static readonly string ADJUSTMENT_CTU_STU_SLDC = "830101-For adjustment of STOA advances with CTU/STU/SLDC/POSOCO charges";
        public static readonly string BOOKING_APPLICATION_FEE = "40401-Booking of POSOCO income -Application Fees";
        public static readonly string NODAL_OPERATING_CHARGES = "40402-Booking of POSOCO income - Operating Charges";
        public static readonly string OPERATING_CHARGES_WRLDC = "380601-Booking of POSOCO income - Operating Charges";
        public static readonly string OPERATING_CHARGES_NRLDC = "380401-Booking of POSOCO income - Operating Charges";
        public static readonly string OPERATING_CHARGES_SRLDC = "380501-Booking of POSOCO income - Operating Charges";
        public static readonly string OPERATING_CHARGES_NERLDC = "380701-Booking of POSOCO income - Operating Charges";
        public static readonly string OPERATING_CHARGES_ERLDC = "380801-Booking of POSOCO income - Operating Charges";
        public static readonly string REFUND_AMOUNT_PARTY_WISE = "810601-REFUND AMOUNT PARTY WISE";
        public static readonly string EVNT_DSBR = "EVNT_DSBR";
        public static readonly string DISBURSEMENT_CTU_DEBIT = "830104-For disbursement of CTU charges";
        public static readonly string DISBURSEMENT_STU_DEBIT = "830103-For disbursement of STU charges";
        public static readonly string DISBURSEMENT_SLDC_DEBIT = "830102-For disbursement of SLDC charges";
        public static readonly string DISBURSEMENT_CTU_CREDIT = "732078-For disbursement of CTU charges";
        public static readonly string DISBURSEMENT_STU_CREDIT = "732078-For disbursement of STU charges";
        public static readonly string DISBURSEMENT_SLDC_CREDIT = "732078-For disbursement of SLDC charges";
        public static readonly string EVNT_REFUND = "EVNT_REFUND";
        public static readonly string REFUND_DEBIT = "810601-Refund";
        public static readonly string REFUND_CREDIT = "732078-Refund";
        public static readonly string UNKNOWN_ERROR_MSG = "An Unexpected Error Occurred";


        // table coulmn constants
        public static readonly string FIELD_TABLE_REGION_MASTER_ID = "ID";
        public static readonly string FIELD_TABLE_REGION_MASTER_NAME = "NAME";
        public static readonly string FIELD_TABLE_REGION_MASTER_RLDC_NAME = "RLDC_NAME";
        public static readonly string FIELD_TABLE_REGION_MASTER_DESCRIPTION = "DESCRIPTION";
        public static readonly string FIELD_TABLE_SIMUL_ATC_MARG_CALC_INC = "SIMUL_ATC_MARG_CALC_INC";
        public static readonly string FIELD_LAST_SUCCESSFUL_TIME = "LastSuccessfultime";
        public static readonly string FIELD_STATUS_MESSAGE = "StatusMsg";
        public static readonly string FIELD_DATE_TIME = "DateTime";

        public static readonly string FIELD_TABLE_GEN_SCH_DATA_ID = "FIELD_TABLE_GEN_SCH_DATA_ID";

        public static string QUERY_GET_TRANSFORMED_APP_DATA = new StringBuilder()
            .Append(" select buyer_region_id,application_type,buyer_state_id,seller_state_id,app_from_date,to_char(to_date(app_to_date,'YYYYMMDD'),'Mon-YYYY') Month_year, ")
            .Append(" status, seller_region_id, id, app_to_date, applicant_id, ")
            .Append(" to_char(application_approved_reqs) as application_approved_reqs, to_char(application_charges) as application_charges, ")
            .Append(" application_no, approval_no, ")
            .Append(" buyer_id, buyer_name, buyer_region_name, buyer_state, ")
            .Append(" name_of_applicant, revision_no, seller_id, seller_name, seller_region_name, seller_state ")
            .Append(" from ")
            .Append(" ( ")
            .Append(" select  y.application_type, y.from_Date as app_from_date, ")
            .Append(" y.to_date as app_to_date, y.applicant_id, ")
            .Append(" json_arrayagg(json_object('date_id' value appr_req.date_id, ")
            .Append(" 'time_block' value appr_req.time_block, ")
            .Append(" 'applied_mw' value appr_req.applied_mw, ")
            .Append(" 'approved_mw' value appr_req.approved_mw, ")
            .Append(" 'route' value appr_req.route ")
            .Append(" ) ")
            .Append(" ) as application_approved_reqs, ")
            .Append(" y.application_charges, ")
            .Append(" y.application_no, y.approval_no, ")
            .Append(" y.buyer_id, y.buyer_name, y.buyer_region_name, y.buyer_region_id, y.buyer_state, y.buyer_state_id, y.id, ")
            .Append(" y.name_of_applicant, y.revision_no, ")
            .Append(" y.seller_id, y.seller_name, y.seller_region_name, y.seller_region_id, y.seller_state, y.seller_state_id, ")
            .Append(" y.status ")
            .Append(" from ")
            .Append(" ( ")
            .Append(" select  x.id, x.applicant_id, x.from_date, x.to_Date, ")
            .Append(" json_arrayagg(json_object('charges_head_type' value x.charges_head_type, ")
            .Append(" 'element_id' value x.element_id, ")
            .Append(" 'charge_type' value x.charge_type, ")
            .Append(" 'injectee_drawee_type' value x.injectee_drawee_type, ")
            .Append(" 'payable_amount' value x.payable_amount, ")
            .Append(" 'paid_amount' value x.paid_amount, ")
            .Append(" 'paid_tds' value x.paid_tds ")
            .Append(" ) ")
            .Append(" ) as application_charges, ")
            .Append(" x.application_no, x.application_type, x.approval_no, ")
            .Append(" x.buyer_id, x.buyer_name, x.buyer_region_id, x.buyer_region_name, x.buyer_state, x.buyer_state_id, ")
            .Append(" x.name_of_applicant, x.revision_no, ")
            .Append(" x.seller_id, x.seller_name, x.seller_region_id, x.seller_region_name, x.seller_state, x.seller_state_id, ")
            .Append(" x.status ")
            .Append(" from ")
            .Append(" ( ")
            .Append(" select  a.id, a.application_no, a.approval_no, a.applicant_id, b.name_of_applicant, a.application_type, a.from_date, a.to_date, ")
            .Append(" a.buyer_id, ub.name as buyer_name, a.nodal_rldc_id as buyer_region_id, rb.name as buyer_region_name, sb.state_id as buyer_state_id, sb.name as buyer_state, ")
            .Append(" a.seller_id, us.name as seller_name, us.region_id as seller_region_id, rs.name as seller_region_name, ss.state_id as seller_state_id, ss.name as seller_state, ")
            .Append(" a.status, a.revision_no, ")
            .Append(" c.charges_head_type, c.element_id, c.charge_type, c.injectee_drawee_type, c.payable_amount, c.paid_amount, c.paid_tds ")
            .Append(" from application a ")
            .Append(" inner ")
            .Append(" join utilities ub ")
            .Append(" on a.buyer_id = ub.utility_id and ub.is_active = 1 ")
            .Append(" inner join utilities us ")
            .Append(" on a.seller_id = us.utility_id and us.is_active = 1 ")
            .Append(" inner join state_master sb ")
            .Append(" on ub.state_id = sb.state_id and sb.is_active = 1 ")
            .Append(" inner join state_master ss ")
            .Append(" on us.state_id = ss.state_id and ss.is_active = 1 ")
            .Append(" inner join region_master rb ")
            .Append(" on a.nodal_rldc_id = rb.id ")
            .Append(" inner join region_master rs ")
            .Append(" on us.region_id = rs.id ")
            .Append(" inner join applicants b ")
            .Append(" on a.applicant_id = b.applicant_id and b.is_active = 1 ")
            .Append(" inner join application_charges c ")
            .Append(" on a.id = c.application_id and a.revision_no = c.revision_no ")
            .Append(" ) x ")
            .Append(" where x.id in ('640', '645', '681', '702', '703') ")
            .Append(" group by x.id, x.application_no, x.approval_no, x.applicant_id, x.name_of_applicant, x.application_type, x.from_Date, x.to_Date, ")
            .Append(" x.buyer_id, x.buyer_name, x.buyer_region_id, x.buyer_region_name, x.buyer_state_id, x.buyer_state, ")
            .Append(" x.seller_id, x.seller_name, x.seller_region_id, x.seller_region_name, x.seller_state_id, x.seller_state, ")
            .Append(" x.status, x.revision_no ")
            .Append(" ) y ")
            .Append(" inner join application_approved_reqs appr_req ")
            .Append(" on y.id = appr_req.application_id and y.revision_no = appr_req.revision_no ")
            .Append(" group by y.id, y.application_no, y.approval_no, y.applicant_id, y.name_of_applicant, y.application_type, ")
            .Append(" y.buyer_id, y.buyer_name, y.buyer_region_id, y.buyer_region_name, y.buyer_state_id, y.buyer_state, ")
            .Append(" y.seller_id, y.seller_name, y.seller_region_id, y.seller_region_name, y.seller_state_id, y.seller_state, ")
            .Append(" y.status, y.revision_no, y.application_charges, y.from_date, y.to_date ")
            .Append(" ) ")
            .ToString();

        public static string QUERY_GET_EMAILS_OF_ABOUT_TO_EXP_KEY = new StringBuilder()
            .Append(@"with api_key_data as
                        (select tp.name API_KEY_NAME, tp.created_on
                        ,to_number(to_char(tp.created_on, 'YYYYMMDD')) created
                        ,to_number(to_char(sysdate, 'YYYYMMDD')) presentdate
                        ,365 - (trunc(sysdate) - trunc(tp.created_on)) Days_Remains
                        , u.login_id TOKEN_FOR_USER 
                        , r.name role_name
                        ,u.user_id, u.email, u.role_id, u.entity_id
                        from tp_auth_scheme tp
                        join users u on tp.key_for_user_id = u.user_id
                        join role r on u.role_id = r.id)
                        select * from api_key_data a
                        where a.Days_Remains between 0 and 30").ToString();

        public static string QUERY_GET_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_IDS = new StringBuilder()
            .Append(" with parent_data as ( ")
            .Append(" SELECT * FROM TRAS_WBES_SCHEDULE_MASTER ")
            .Append(" WHERE DATE_ID BETWEEN :FromDate AND :ToDate ")
            .Append(" order by date_id desc ")
            .Append(" fetch first 15 rows only ) ")
            .Append(" select M.TRAS_WSM_ID AS ID from TRAS_WBES_SCHEDULE_MASTER M ")
            .Append(" join parent_data P ON P.TRAS_WSM_ID = M.TRAS_WSM_ID")
        .ToString();

        public static string QUERY_GET_TRAS_RLDC_GENERATOR_SELLER_WISE_DETAIL_IDS = new StringBuilder()
             .Append(" with parent_data as ( ")
             .Append(" SELECT * FROM TRAS_WBES_SCHEDULE_MASTER ")
             .Append(" WHERE DATE_ID BETWEEN :FromDate AND :ToDate ")
             .Append(" order by date_id desc ")
             .Append(" fetch first 15 rows only ) ")
             .Append(" select D.TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID AS ID from TRAS_WBES_SCHEDULE_GENERATOR_DETAILS D  ")
             .Append(" join parent_data P ON P.TRAS_WSM_ID = D.TRAS_RLDC_GENERATOR_SHORTFALL_MASTER_ID ")
        .ToString();        

        public static string QUERY_DELETE_TRAS_RLDC_GENERATOR_SHORTFALL_MASTER = new StringBuilder()
        .Append(" DELETE FROM TRAS_WBES_SCHEDULE_MASTER ")
        .ToString();

        public static string QUERY_DELETE_TRAS_RLDC_GENERATOR_SELLERWISE_DETAIL = new StringBuilder()
        .Append(" DELETE FROM TRAS_WBES_SCHEDULE_GENERATOR_DETAILS ")
        .ToString();

        public static string QUERY_DELETE_TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE = new StringBuilder()
        .Append("	DELETE FROM TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE ")
        .Append("	WHERE DATE_ID IN ( ")
        .Append("    SELECT DISTINCT DATE_ID  ")
        .Append("    FROM TRAS_RLDC_GENERATOR_DETAIL_SPINNING_RESERVE  ")
        .Append("    WHERE DATE_ID BETWEEN :fromDate AND :ToDate  ")
        .Append("    ORDER BY DATE_ID DESC ")
        .Append("    FETCH FIRST 15 ROWS ONLY ")
        .Append("	) ")
        .ToString();

    }

}
