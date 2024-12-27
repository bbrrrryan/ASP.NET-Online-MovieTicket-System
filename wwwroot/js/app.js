// Initiate GET request (AJAX-supported)
$(document).on('click', '[data-get]', e => {
    e.preventDefault();
    const url = e.target.dataset.get;
    location = url || location;
});

// Trim input
$('[data-trim]').on('change', e => {
    e.target.value = e.target.value.trim();
});

console.log("Live");
$('#myModal').on('shown.bs.modal', function () {
    $('#myInput').trigger('focus')
})


$(document).on('click', '[data-post]', function (e) {
    e.preventDefault(); // 阻止默认行为（即跳转）

    const url = e.target.dataset.post;  // 获取URL
    const f = $('<form>').appendTo(document.body)[0];  // 创建表单元素
    f.method = 'post';  // 设置表单方法为 POST
    f.action = url || location;  // 设置表单的 action 为指定的 URL 或当前位置

    // 如果需要，您可以在这里动态添加其他隐藏字段（如 ID）
    const input = $('<input>').attr('type', 'hidden').attr('name', 'id').val($(e.target).data('id'));
    $(f).append(input);

    f.submit();  // 提交表单
});


// ============================================================================
// Nav Bar / Slide Bar Function
// ============================================================================

$(document).ready(function () {
    // Menu toggle functionality
    $('.menu-toggle').on('click', function () {
        $('.sidebar').toggleClass('active');
        $('.content').toggleClass('full-width');

        if ($('.sidebar').hasClass('active')) {
            $('.menu-toggle i').removeClass('fas fa-bars').addClass('fas fa-times');
        } else {
            $('.menu-toggle i').removeClass('fas fa-times').addClass('fas fa-bars');
        }
    });

    // Get current page path
    var currentPath = window.location.pathname;
    var isActiveSet = false;

    // Iterate over all links to match current path
    $('.sidebar ul li a').each(function () {
        var linkPath = $(this).attr('href');
        if (currentPath === linkPath) {
            $(this).addClass('active');
            $(this).find('i').addClass('active-icon');
            isActiveSet = true;
        } else {
            $(this).removeClass('active');
            $(this).find('i').removeClass('active-icon');
        }
    });

    // Default to "/Admin" if no active link is found
    if (!isActiveSet) {
        $('.sidebar ul li a[href="/Admin"]').addClass('active');
        $('.sidebar ul li a[href="/Admin"] i').addClass('active-icon');
    }

    // Click on menu item to toggle active class
    $('.sidebar ul li a').on('click', function () {
        $('.sidebar ul li a').removeClass('active');
        $('.sidebar ul li a i').removeClass('active-icon');
        $(this).addClass('active');
        $(this).find('i').addClass('active-icon');
    });

    // Shortcut key Ctrl + D to toggle sidebar
    $(document).keydown(function (event) {
        if (event.ctrlKey && event.key === 'd') {
            event.preventDefault();
            $('.sidebar').toggleClass('active');
            $('.content').toggleClass('full-width');
        }
    });

    // Shortcut key Ctrl + Esc to logout
    $(document).keydown(function (event) {
        if (event.ctrlKey && event.key === 'Escape') {
            event.preventDefault();  // Prevent the default action (if any)
            window.location.href = '@Url.Action("Logout", "Account")'; // Trigger logout action by redirecting
        }
    });
});








//Hidden form
// JavaScript to toggle the Add Category form
document.getElementById("addCategoryButton").addEventListener("click", function () {
    document.getElementById("addCategoryForm").style.display = "block";
    this.style.display = "none";
});

document.getElementById("cancelCategoryFormButton").addEventListener("click", function () {
    document.getElementById("addCategoryForm").style.display = "none";
    document.getElementById("addCategoryButton").style.display = "inline-block";
});

// JavaScript to toggle the Add Movie form
document.getElementById("addMovieButton").addEventListener("click", function () {
    document.getElementById("addMovieForm").style.display = "block";
    this.style.display = "none";
});

document.getElementById("cancelMovieFormButton").addEventListener("click", function () {
    document.getElementById("addMovieForm").style.display = "none";
    document.getElementById("addMovieButton").style.display = "inline-block";
});

// JavaScript to toggle form visibility
document.getElementById('addSnackButton').addEventListener('click', function () {
    const form = document.getElementById('addSnackForm');
    form.style.display = (form.style.display === 'none' || form.style.display === '') ? 'block' : 'none';
});

// JavaScript to hide the form when cancel is clicked
document.getElementById('cancelSnackFormButton').addEventListener('click', function () {
    document.getElementById('addSnackForm').style.display = 'none';
});



// Preview image logic
document.getElementById("banner").addEventListener("change", function (event) {
    const input = event.target;
    const file = input.files[0];
    const preview = document.getElementById("previewImage");

    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            preview.src = e.target.result;
        };
        reader.readAsDataURL(file);
    }
});