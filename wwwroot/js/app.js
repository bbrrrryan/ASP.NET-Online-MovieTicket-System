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
    // 菜单按钮功能
    $('.menu-toggle').on('click', function () {
        $('.sidebar').toggleClass('active');
        $('.content').toggleClass('full-width');

        if ($('.sidebar').hasClass('active')) {
            $('.menu-toggle i').removeClass('fas fa-bars').addClass('fas fa-times');
        } else {
            $('.menu-toggle i').removeClass('fas fa-times').addClass('fas fa-bars');
        }
    });

    // 获取当前页面路径
    var currentPath = window.location.pathname;

    var isActiveSet = false; // 标记是否设置了 active

    // 遍历所有链接，匹配当前路径
    $('.sidebar ul li a').each(function () {
        var linkPath = $(this).attr('href');
        if (currentPath === linkPath) {
            $(this).addClass('active'); // 设置当前路径为 active
            $(this).find('i').addClass('active-icon'); // 设置图标的 active 样式
            isActiveSet = true; // 标记已设置 active
        } else {
            $(this).removeClass('active'); // 移除非当前路径的 active
            $(this).find('i').removeClass('active-icon'); // 移除图标的 active 样式
        }
    });

    // 如果未匹配到任何路径，默认设置 "/Admin" 为 active
    if (!isActiveSet) {
        $('.sidebar ul li a[href="/Admin"]').addClass('active');
        $('.sidebar ul li a[href="/Admin"] i').addClass('active-icon');
    }

    // 点击菜单项时切换 active 类
    $('.sidebar ul li a').on('click', function () {
        $('.sidebar ul li a').removeClass('active');
        $('.sidebar ul li a i').removeClass('active-icon');
        $(this).addClass('active');
        $(this).find('i').addClass('active-icon');
    });

});

//Short Cut Key
// 快捷键监听 Ctrl + D
$(document).keydown(function (event) {
    if (event.ctrlKey && event.key === 'd') {
        event.preventDefault();  // 阻止默认的 Ctrl+D 功能（如书签）
        $('.sidebar').toggleClass('active'); // 切换 sidebar 的显示/隐藏
        $('.content').toggleClass('full-width'); // 切换 content 宽度
    }
});

// 快捷键监听 Ctrl + Z (返回上一页)
$(document).keydown(function (event) {
    if (event.ctrlKey && event.key === 'z') {
        event.preventDefault();  // 阻止默认行为
        window.history.back();  // 返回上一页
    }
});

// 快捷键监听 Ctrl + Y (前进到下一页)
$(document).keydown(function (event) {
    if (event.ctrlKey && event.key === 'y') {
        event.preventDefault();  // 阻止默认行为
        window.history.forward();  // 前进到下一页
    }
});

// 快捷键监听 Ctrl + L (执行登出操作)
$(document).keydown(function (event) {
    if (event.ctrlKey && event.key === 'l') {
        event.preventDefault();  // 阻止默认行为

        // 发送 AJAX 请求到 AccountController 的 Logout 方法
        $.ajax({
            url: '/Account/Logout',  // 指向正确的控制器和方法
            type: 'GET',             // 或 'POST'，根据你的需求
            data: { returnURL: window.location.href },  // 可以传递当前页面的 URL 作为返回地址
            success: function (response) {
                if (response.success) {
                    window.location.href = response.redirectURL || '/';  // 重定向到首页或者指定 URL
                }
            },
            error: function (xhr, status, error) {
                console.error('Logout failed:', error);
            }
        });
    }
});




//Hidden form
// JavaScript to toggle form visibility
document.getElementById('addMovieButton').addEventListener('click', function () {
    const form = document.getElementById('addMovieForm');
    form.style.display = (form.style.display === 'none' || form.style.display === '') ? 'block' : 'none';
});

// JavaScript to hide the form when cancel is clicked
document.getElementById('cancelMovieFormButton').addEventListener('click', function () {
    document.getElementById('addMovieForm').style.display = 'none';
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

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")
    .build();

connection.on("ReceiveNotification", (message) => {
    alert(message); // Or display the message in the UI
});

connection.start().catch(err => console.error(err));
