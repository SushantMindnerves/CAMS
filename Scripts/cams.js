var idleTime = 0;
$(document).ready(function () {
    $(".dateRange").hide();
     
    //Increment the idle time counter every minute.
    var idleInterval = setInterval(timerIncrement, 60000); // 1 minute

    //Zero the idle timer on mouse movement.
    $(this).mousemove(function (e) {
        idleTime = 0;
    });
    $(this).keypress(function (e) {
        idleTime = 0;
    });


    if ($('#Team option:selected').text() == 'All')
        $("#Team_name").text($("#month").val());
    else
        $("#Team_name").text($('#Team option:selected').text() + ", " + $("#month").val());

    $("#Report").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "10%" }, { targets: [2], width: "10%" }, { targets: [3], width: "10%" }, { targets: [4], width: "15%" },
            { targets: [5], width: "10%" }, { targets: [6], width: "10%" }, { targets: [7], width: "10%" }, { targets: [8], width: "15%" }],
        bFilter: false,
        bInfo: false,
        paging: false,
        order: [[0, "desc"]],
        responsive: true
    });

    $("#SevenDaysAttendance").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "7%" }, { targets: [2], width: "10%" }, { targets: [3], width: "10%" },
        { targets: [4], width: "7%" }, { targets: [5], width: "7%" }, { targets: [6], width: "7%" }, { targets: [7], width: "7%" }, { targets: [8], width: "7%" },
        { targets: [9], width: "7%" }, { targets: [10], width: "7%" }, { targets: [11], width: "7%" }, { targets: [12], width: "7%" }, ],
        bFilter: false,
        bInfo: false,
        paging: false,
        order: [[0, "desc"]],
        responsive: true
    });

    $("#Attendancelist").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "7%" }, { targets: [2], width: "10%" }, { targets: [3], width: "10%" },
        { targets: [4], width: "7%" },{ targets: [5], width: "7%" },{ targets: [6], width: "7%" },{ targets: [7], width: "7%" },{ targets: [8], width: "7%" },
        { targets: [9], width: "7%" }, { targets: [10], width: "7%" }, { targets: [11], width: "7%" }, { targets: [12], width: "7%" }, ],
        paging: false,
        order: [[0, "desc"]],
        responsive: true
    });

    $("#tblContactor,#tblManager").DataTable({
        responsive: true
    });

    //$("#AdminYearDash").DataTable({
    //    order: [[0, "desc"]]
    //});

    $(".YearDash").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "8%" }, { targets: [2], width: "9%" }, { targets: [3], width: "10%" }, { targets: [4], width: "10%" },
            { targets: [5], width: "8%" }, { targets: [6], width: "10%" }, { targets: [7], width: "10%" }, { targets: [8], width: "10%" }, { targets: [8], width: "15%" }],
        responsive: true
    });

    $("#TeamReport").DataTable({
        bFilter: false,
        bLengthChange: false,
        bInfo: false,
        paging: false,
        bSort: false,
        createdRow: function (row, data, dataIndex) {
            if (data[0] === 'Total Present' || data[0] === 'Flexi Leaves + Comp-Off + Holiday' || data[0] === 'Total Leaves') {
                // Add COLSPAN attribute
                $('td:eq(1)', row).attr('colspan', 2);
                // Center horizontally
                $('td:eq(1)', row).attr('align', 'center');
                // Hide required number of columns
                // next to the cell with COLSPAN attribute
                $('td:eq(2)', row).css('display', 'none');
            }
        }
    });

    $("#TimesheetReport").DataTable({
        bFilter: false,
        bLengthChange: false,
        bInfo: false,
        paging: false,
        bSort: false,
        createdRow: function (row, data, dataIndex) {
            if (data[0] === 'Total Present' || data[0] === 'Flexi Leaves + Comp-Off + Holiday' || data[0] === 'Total Leaves' || data[0] === 'Round Off' || data[0] === 'Total Billable Days') {
                // Add COLSPAN attribute
                $('td:eq(1)', row).attr('colspan', 2);
                // Center horizontally
                $('td:eq(1)', row).attr('align', 'center');
                // Hide required number of columns
                // next to the cell with COLSPAN attribute
                $('td:eq(1)', row).css('display', 'none');
            }
        }
    });

    $("#approvallisttbl, #Cancellisttbl, #punchlisttbl").DataTable({
        autoWidth: false,
        columnDefs: [{ orderable: false, targets: [0], width: "2%" },
        { targets: [1], width: "10%" }, { targets: [2], width: "10%" }, { targets: [3], width: "10%" }, { targets: [4], width: "10%" },
        { targets: [5], width: "10%" }, { targets: [6], width: "10%" }, { targets: [7], width: "18%" }, { targets: [8], width: "20%" }],
        //bFilter: false,
        //bLengthChange: false,
        //bInfo: false,
        //"bSort" : false,
        "order": [[1, "desc"]],
        responsive: true
    });

    $("#leavelist").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "13%" }, { targets: [2], width: "12%" },
            { targets: [3], width: "25%" }, { targets: [4], width: "15%" },{targets:[5],width:"15%"}, { targets: [6], width: "10%" }],
        "order": [[0, "desc"]],
        responsive: true
    });

    $("#startdate").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
        onSelect: function (selected) {
            console.log(selected);
            var dt = new Date(selected);
            dt.setDate(dt.getDate() + 1);
            $("#enddate").datepicker("option", "minDate", dt);
        }
    });

    $("#enddate").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
        onSelect: function (selected) {
            var dt = new Date(selected);
            dt.setDate(dt.getDate() - 1);
            $("#startdate").datepicker("option", "maxDate", dt);
        }
    });

    $(".datepicker").datepicker({
        changeMonth: true,
        changeYear: true,
        showButtonPanel: true,
        dateFormat: 'M yy',
        maxDate: 0,
        onClose: function (dateText, inst) {
            var month = $("#ui-datepicker-div .ui-datepicker-month :selected").val();
            var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
            $('.datepicker').datepicker('setDate', new Date(year, month, 1));
        }
    });

    $("#joindate").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    });

    $("#relievedate").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
        minDate: $("#joindate").val()
    });

    $(".dobdatepicker").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
        changeYear: true
    });

    $('#sevenDays').click(function () {
        if ($(this).is(':checked')) {
            $(".dateRange").hide();
            $("#sevendaysdiv").show();
            $("#DateRangeDiv").hide();
        }
    });

    $('#filterDates').click(function () {
        if ($(this).is(':checked')) {
            $(".dateRange").show();
            $("#sevendaysdiv").hide();
            $("#DateRangeDiv").show();
        }
    });

    $("#search").click(function (e) {
        var fromdate = new Date($("#startdate").val());
        var endDate = new Date($("#enddate").val());
        if (fromdate == "Invalid Date" && endDate == "Invalid Date") {
            $("#startDatelbl").text("Start date should Required");
            $("#startdate").addClass("border-red");
            $("#endDatelbl").text("End date should Required");
            $("#enddate").addClass("border-red");
            return false;
        } else if (fromdate != "Invalid Date" && endDate == "Invalid Date") {
            $("#startDatelbl").text("");
            $("#startdate").addClass("border-green");
            $("#endDatelbl").text("End date should Required");
            $("#enddate").addClass("border-red");
            return false;
        } else if (fromdate == "Invalid Date" && endDate != "Invalid Date") {
            $("#startDatelbl").text("Start date should Required");
            $("#startdate").addClass("border-end");
            $("#endDatelbl").text("");
            $("#enddate").addClass("border-green");
            return false;
        }
        else {
            $("#startDatelbl").text("");
            $("#endDatelbl").text("");
            $("#enddate").addClass("border-green");
            console.log(fromdate + " " + endDate);
            fromdate = fromdate.toUTCString();
            endDate = endDate.toUTCString();
            var actionurl = $(this).data('request-url');
            var iData = { 'StartDate': fromdate, 'EndDate': endDate };
            $.ajax({
                url: actionurl,
                data: iData,
                type: 'get',
                success: function (data) {
                    $('#DateRangeDiv').html(data);
                }
            });
        }
    });

    $("#EndWork").click(function () {
        $('.modal-header').removeClass('alert-danger').addClass('alert-success');
        $('.success-message').html("Are you sure you wish to close your working hour?");
        $('.cancel-stop').text("Cancel");
        $('.accept-prompt').css('display', 'block');
        $("#workModal").modal('show');
    });

    $(".accept-prompt").click(function () {
        var actionurl = $(this).data('request-url');
        $.ajax({
            url: actionurl,
            type: 'get',
            success: function (data) {
                if (data) {
                    $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                    //hide ok button as it is not necessary
                    $('.accept-prompt').css('display', 'none');
                    $('.cancel-stop').text("OK");
                    $('.success-message').html(data);
                }
            }
        });
    });

    //leave list jquery
    $('#headChk').click(function (e) {
        $('[name="bodyChk[]"]').prop('checked', this.checked);
        if ($('[name="bodyChk[]"]:checked').length > 0)
            $('#form_submit').show();
        else
            $('#form_submit').hide();
    });

    $('[name="bodyChk[]"]').click(function (e) {
        if ($('[name="bodyChk[]"]:checked').length == $('[name="bodyChk[]"]').length || !this.checked)
            $('#headChk').prop('checked', this.checked);
        if ($('[name="bodyChk[]"]:checked').length > 0)
            $('#form_submit').show();
        else
            $('#form_submit').hide();
    });

    $('#cancelheadChk').click(function (e) {
        $('[name="cancelbodyChk[]"]').prop('checked', this.checked);
        if ($('[name="cancelbodyChk[]"]:checked').length > 0)
            $('#cancel_form_submit').show();
        else
            $('#cancel_form_submit').hide();
    });

    $('[name="cancelbodyChk[]"]').click(function (e) {
        if ($('[name="cancelbodyChk[]"]:checked').length == $('[name="cancelbodyChk[]"]').length || !this.checked)
            $('#cancelheadChk').prop('checked', this.checked);
        if ($('[name="cancelbodyChk[]"]:checked').length > 0)
            $('#cancel_form_submit').show();
        else
            $('#cancel_form_submit').hide();
    });
    
    $('#punchheadChk').click(function (e) {
        $('[name="punchbodyChk[]"]').prop('checked', this.checked);
        if ($('[name="punchbodyChk[]"]:checked').length > 0)
            $('#punch_button').show();
        else
            $('#punch_button').hide();
    });
    //$('[name="punchbodyChk[]"]').click(function (e) {
    $("#punchlisttbl").on("click", '[name="punchbodyChk[]"]', function (e) {
        if ($('[name="punchbodyChk[]"]:checked').length == $('[name="punchbodyChk[]"]').length || !this.checked)
            $('#punchheadChk').prop('checked', this.checked);
        if ($('[name="punchbodyChk[]"]:checked').length > 0)
            $('#punch_button').show();
        else
            $('#punch_button').hide();
    });

    var form;
    var bulkaction;
    $(".btn-approve").click(function () {
        $('.success-message').html('').html('Are you sure you wish to Approve selected?');
        $('#BulkActionModel').modal('show');
        form = $(this).closest('form');
        bulkaction = $(this).data('action');
        return false;
    });

    $(".btn-reject").click(function () {
        $('.success-message').html('').html('Are you sure you wish to Reject selected?');
        $('#BulkActionModel').modal('show');
        form = $(this).closest('form');
        bulkaction = $(this).attr('formaction');
        return false;
    });

    $(".bulk-confirm").click(function () {
        form.attr('action', bulkaction);
        form.submit();
    });

    var LeaveId;
    var actionMethod;
    $('.delete-prompt').click(function () {
        LeaveId = $(this).attr('id');
        $('#myModal').modal('show');
    });

    $("#approvallisttbl, #Cancellisttbl, #punchlisttbl").on("click", ".approved-prompt", function () {
    //$('.approved-prompt').click(function () {
        var attr = $(this).attr('id').split('_');
        actionMethod = attr[0];
        LeaveId = attr[1];
        $('.modal-header').removeClass('alert-danger').addClass('alert-success');
        $('#actionAandR').val("approved");
        $('.success-message').html('').html('Are you sure you wish to Approve?');
        $('#myModal').modal('show');
    });

    $('.reject-prompt').click(function () {
        var attr = $(this).attr('id').split('_');
        actionMethod = attr[0];
        LeaveId = attr[1];
        $('#actionAandR').val("reject");
        $('.success-message').html('').html('Are you sure you wish to Reject?');
        $('#myModal').modal('show');
    });

    $('.cancel-prompt').click(function () {
        LeaveId = $(this).attr('id');
        $('.cancel-comment').show();
        $('#actionAandR').val("cancel");
        $('.success-message').html('').html('Are you sure you wish to cancel?');
        $('#myModal').modal('show');
    });

    $('.delete-confirm').click(function () {
        if (LeaveId != '') {
            var iData; var Action;
            if ($('#actionAandR').val() == "approved")
                iData = { 'Id': LeaveId, 'status': 'Approved', 'comment': $('#comment').val() };
            if ($('#actionAandR').val() == "reject")
                iData = { 'Id': LeaveId, 'status': 'Reject', 'comment': $('#comment').val() };
            if ($('#actionAandR').val() == "cancel")
                iData = { 'Id': LeaveId, 'status': 'Pending for Cancelled', 'comment': $('#comment').val() };
            if ($('#actionAandR').val() == "")
                iData = { 'Id': LeaveId, 'status': 'Cancelled', 'comment': $('#comment').val() };
            console.log(iData);
            if (actionMethod == "punch")
                Action = './changeSinglePunchStatus';
            if (actionMethod == "cancel")
                Action = './changeSingleCancellationStatus';
            if (actionMethod == "approval")
                Action = './changeLeaveStatus';
            if (actionMethod === undefined)
                Action = './changeLeaveStatus';
            console.log(Action);
            $.ajax({
                url: Action,
                data: iData,
                type: 'get',
                success: function (data) {
                    if (data) {
                        //now re-using the boostrap modal popup to show success message.
                        //dynamically we will change background colour
                        if ($('.modal-header').hasClass('alert-danger')) {
                            $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                            //hide ok button as it is not necessary
                            $('.delete-confirm').css('display', 'none');
                            $('.cancel-comment').hide();
                        }
                        if ($('.modal-header').hasClass('alert-success')) {
                            $('.delete-confirm').css('display', 'none');
                        }
                        $("#modalcancel").text("OK");
                        $('.success-message').html(iData.status + ' successfully');
                    }
                }, error: function (err) {
                    console.log(err);
                    if (!$('.modal-header').hasClass('alert-danger')) {
                        $('.modal-header').removeClass('alert-success').addClass('alert-danger');
                        $('.delete-confirm').css('display', 'none');
                    }
                    $('.success-message').html(err.statusText);
                }
            });
        }
    });

    //function to reset bootstrap modal popups
    $("#myModal").on("hidden.bs.modal", function () {
        $(".modal-header").removeClass(' ').addClass('alert-danger');
        $('.delete-confirm').css('display', 'inline-block');
        $('.success-message').html('').html('Are you sure you wish to Cancel?');
        if ($('.modal-header').hasClass('alert-success')) {
            window.location.href = './list';
        }
    });

    //leave add jquery
    $(".adddatepicker").datepicker({
        dateFormat: 'dd-M-yy'
    });

    $('.leavetype').change(function () {
        console.log($("option:selected", this).text());
        if ($("option:selected", this).text() == "Half Day" || $("option:selected", this).text() == "Personal Short Leave") {
            $("#LeaveSubType_" + $(this).attr("id").slice(-1)).removeAttr('disabled');
        } else {
            $("#LeaveSubType_" + $(this).attr("id").slice(-1)).val('');
            $("#LeaveSubType_" + $(this).attr("id").slice(-1)).attr("disabled", 'disable');
        }
    });

    //consultant punch List
    var punchId;
    $("#ManualPunchtbl").DataTable({
        autoWidth: false,
        columnDefs: [{ targets: [0], width: "10%" }, { targets: [1], width: "10%" }, { targets: [2], width: "11%" }, { targets: [3], width: "7%" },
        { targets: [4], width: "7%" }, { targets: [5], width: "24%" }, { targets: [6], width: "10%" }, { targets: [7], width: "13%" }, { targets: [7], width: "10%" }],
        "order": [[0, "desc"]],
        responsive: true
    });

    $(".punch-cancel-prompt").click(function () {
        punchId = $(this).attr('id');
        $("#PunchModal").modal('show');
    });

    $(".cancel-confirm").click(function () {
        var actionurl = $(this).data('request-url');
        console.log(actionurl);
        if (punchId != null) {
            var iData = { 'PunchId': punchId, 'status': 'Cancelled' };
            $.ajax({
                url: actionurl,
                method: 'POST',
                data: iData,
                success: function (data) {
                    if (data) {
                        if ($('.modal-header').hasClass('alert-danger')) {
                            $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                            $('.cancel-confirm').css('display', 'none');
                        }
                        $("#cancelbtn").text("OK");
                        $('.success-message').html('Manual Attendance ' + iData.status + ' successfully');
                    }
                }
            });
        }
    });

    $("#PunchModal").on("hidden.bs.modal", function () {
        $(".modal-header").removeClass(' ').addClass('alert-danger');
        $('.delete-confirm').css('display', 'inline-block');
        $('.success-message').html('').html('Are you sure you wish to Cancel this Manual Attendance?');
        if ($('.modal-header').hasClass('alert-success')) {
            window.location.href = './list';
        }
    });

    //consultant punch add
    $(".PunchDatepicker").datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0,
    });

    $('#Incheck').click(function (e) {
        if (this.checked)
            $("#InTime").attr("disabled", false);
        else
            $("#InTime").attr("disabled", true);
    });

    $('#Outcheck').click(function (e) {
        if (this.checked)
            $("#OutTime").attr("disabled", false);
        else
            $("#OutTime").attr("disabled", true);
    });

    $("form").validate({
        rules: {
            PunchDate: "required",
            Reason: "required",
            InTime: "required",
            OutTime: "required"
        },
        messages: {
            PunchDate: "Please specify Punch Date",
            Reason: "Please specify Reason",
            InTime1: "Please specify In-Time",
            OutTime1: "Please specify Out-Time"
        }
    });


    ////// Timesheet Query here ////
    var TodayDate = new Date();
    var day = "@ViewBag.DaysinMonth";
    var endDate = new Date(Date.parse($("#month").val()));
    if (TodayDate.getMonth() <= endDate.getMonth() && TodayDate.getYear() <= endDate.getYear()) {
        $("#review").hide();
        console.log(TodayDate.getMonth() + " " + endDate.getMonth());
    }

    $("#company_name").text($('#ComapnyId option:selected').text() + " | " + $("#month").val());


    var timesheetaction;
    $("#review").click(function () {
        timesheetaction = $(this).text();
        if (timesheetaction === " Verify Timesheet")
            $('.success-message').html('Click OK to verify timesheet for ' + $("#month").val() + '?');
        if (timesheetaction === " Review Timesheet")
            $('.success-message').html('Click OK to review timesheet for ' + $("#month").val() + '<br/> This action will send the timesheet to Purchase team.');
        $("#TimesheetModal").modal('show');
    });

    $("#ReviewVerify").click(function () {
        timesheetaction = 'VerifyAndReview'
        $('.success-message').html('Click OK to verify and review timesheet for ' + $("#month").val() + '<br/> This action will send the timesheet to Purchase team.');
        $("#TimesheetModal").modal('show');
    });

    $('.mark-confirm').click(function () {
        var method;
        //alert($('#TeamId').val());
        var iData = { 'Month': $("#month").val(), 'CompanyId': $('#ComapnyId').val(), 'TeamId': $('#TeamId').val()}
        if (timesheetaction === " Verify Timesheet")
            method = './MarkAsVerified';
        if (timesheetaction === " Review Timesheet")
            method = './MarkAsReviewed';
        if (timesheetaction === "VerifyAndReview")
            method = './MarkAsVerifiedAndReviewed';
        console.log(method);
        $.ajax({
            url: method,
            data: iData,
            type: 'GET',
            success: function (data) {
                if (data) {
                    if ($('.modal-header').hasClass('alert-danger')) {
                        $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                        $('.mark-confirm').css('display', 'none');
                    }
                    if ($('.modal-header').hasClass('alert-success')) {
                        $('.mark-confirm').css('display', 'none');
                    }
                    $("#modalcancel").text("OK");
                    $("#review").hide();
                    $('.success-message').html('Timesheet Verified successfully!!!');
                }
            }, error: function (err) {
                console.log(err);
                if (!$('.modal-header').hasClass('alert-danger')) {
                    $('.modal-header').removeClass('alert-success').addClass('alert-danger');
                    $('.delete-confirm').css('display', 'none');
                }
                $('.success-message').html(err.statusText);
            }
        });
    });

    //contractor prompt
    var contractorId;
    $("#tblContactor").on('click', '.active-prompt', function () {
        $('.success-message').html("Are you sure to In-active Contractor?");
        var attr = $(this).attr('id').split('_');
        contractorId = attr[1];
        $("#ContractorModal").modal('show');
    });

    $("#tblContactor").on('click', '.inactive-prompt', function () {
        $('.success-message').html("Are you sure to Active a Contractor?");
        var attr = $(this).attr('id').split('_');
        contractorId = attr[1];
        $("#ContractorModal").modal('show');
    });

    $(".contactor-status").click(function () {
        $.ajax({
            url: "./changeStatus",
            data: { 'id': contractorId },
            type: 'GET',
            success: function (data) {
                if (data == "Success")
                {
                    if ($('.modal-header').hasClass('alert-danger')) {
                        $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                        $('.contactor-status').css('display', 'none');
                    }
                    $('.success-message').html("Changed Status Successfully.!!!");
                    $('.cancel-status').text("Ok");
                }
            }
        });
    });

    $("#ContractorModal").on("hidden.bs.modal", function () {
        if ($('.modal-header').hasClass('alert-success')) {
            window.location.href = './list';
        }
    });

    $("#isRelieve").change(function () {
        if ($("#isRelieve").is(':checked')) {
            $("#relievedate").removeAttr("disabled");
        } else {
            $("#relievedate").attr("disabled", "true");
        }
    });

    $(".manager-status").click(function () {
        $.ajax({
            url: "./changeStatus",
            data: { 'MangerId': $("#hiddenId").val() },
            type: 'GET',
            success: function (data) {
                if (data == "Success") {
                    if ($('.modal-header').hasClass('alert-danger')) {
                        $('.modal-header').removeClass('alert-danger').addClass('alert-success');
                        $('.manager-status').css('display', 'none');
                    }
                    $('.success-message').html("Changed Status Successfully.!!!");
                    $('.cancel-status').text("Ok");
                }
            }
        });
    });

    $("#ManagerModal").on("hidden.bs.modal", function () {
        if ($('.modal-header').hasClass('alert-success')) {
            window.location.href = './list';
        }
    });
    
});
$(function() {
    $('#btnsubmit').click(function (e) {
        debugger;
        e.preventDefault();
        var _this = $(this);
        var _form = _this.closest("form");
        var isRemark;
        if ($("#Remark").val() == "") {
            $("#Remark").css("border", "1px solid red");
            isRemark = false;
        } else {
            $("#Remark").css("border", "1px solid green");
            isRemark = true
        }
        var isvalid = _form.valid();  // Tells whether the form is valid
        if (isvalid && isRemark) {
            var totalrowcount = $("#totalrow").val();
            var leaves = [];
            for (i = 0; i < totalrowcount; i++) {
                var l = new Object();
                l.LeaveDate = $("#LeaveDate_" + i).val();
                l.LeaveType = $("#LeaveType_" + i).val();
                l.Remark = $("#Remark").val();
                if (!($("#LeaveSubType_" + i).prop('disabled')))
                    l.LeaveSubType = $("#LeaveSubType_" + i).val();
                leaves.push(l);
            }
            var model = new Object();
            model.LeaveDetails = leaves;
            if (model != null) {
                var actionurl = $(this).data('request-url');
                $.ajax({
                    type: "POST",
                    url: actionurl,
                    data: JSON.stringify(model),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        console.log(response);
                        if (response == 'success') {
                            window.location.href = './list';
                        } else {
                            if ($('#LeaveType_0 option:selected').text() == "Three Late Coming" || $('#LeaveType_0 option:selected').text() == "Personal Short Leave")
                            {
                                $('.success-message').html($('#LeaveType_0 option:selected').text() +" is not applicable here")
                            }
                            $('#AddLeaveModal').modal('show');
                        }
                    }
                })
           }
        }
    });
});


function timerIncrement() {
    idleTime = idleTime + 1;
    if (idleTime > 21) { // 10 minutes
        window.location.reload();
    }
}

function changeManagerStatus(ManagerId, status) {
    $("#hiddenId").val(ManagerId);
    $('.success-message').html("Are you sure to "+ status +" a Contractor?");
    $("#ManagerModal").modal('show');
}