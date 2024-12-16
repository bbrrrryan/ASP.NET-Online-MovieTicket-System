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
    $('.menu-toggle').on('click', function () {
        $('.sidebar').toggleClass('active');
        $('.content').toggleClass('full-width');
        if ($('.sidebar').hasClass('active')) {
            $('.menu-toggle i').removeClass('fas fa-bars').addClass('fas fa-times');
        } else {
            $('.menu-toggle i').removeClass('fas fa-times').addClass('fas fa-bars');
        }
    });

    // 点击菜单项时切换 active 类
    $('.sidebar ul li a').on('click', function () {
        $('.sidebar ul li a').removeClass('active'); // 移除其他菜单项的 active
        $(this).addClass('active'); // 为当前点击的菜单项添加 active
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