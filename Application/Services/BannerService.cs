using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

public class BannerService
{
    private readonly IBannerRepository _bannerRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductRepository _productRepository;
    private readonly ValidationService _validationService;

    public BannerService(
        IBannerRepository bannerRepository,
        ICategoryRepository categoryRepository,
        IProductRepository productRepository,
        ValidationService validationService)
    {
        _bannerRepository = bannerRepository;
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
        _validationService = validationService;
    }

    public async Task<List<BannerDto>> GetActiveAsync()
    {
        List<Banner> banners = await _bannerRepository.GetActiveAsync();
        return banners.Select(BannerDto.From).ToList();
    }

    public async Task<List<BannerDto>> GetAllForAdminAsync()
    {
        List<Banner> banners = await _bannerRepository.GetAllAsync();
        return banners.Select(BannerDto.From).ToList();
    }

    public async Task<BannerDto?> GetByIdAsync(int id)
    {
        Banner? banner = await _bannerRepository.GetByIdAsync(id);
        return banner == null ? null : BannerDto.From(banner);
    }

    public async Task<BannerDto> CreateAsync(BannerInputDto input)
    {
        (string cleanImageUrl, string actionType, int? targetId) = await ValidateInputAsync(input);

        Banner banner = new Banner
        {
            Title = input.Title.Trim(),
            Subtitle = string.IsNullOrWhiteSpace(input.Subtitle) ? null : input.Subtitle.Trim(),
            ImageUrl = cleanImageUrl,
            ActionType = actionType,
            TargetId = targetId,
            SortOrder = input.SortOrder,
            IsActive = input.IsActive
        };

        await _bannerRepository.AddAsync(banner);
        return BannerDto.From(banner);
    }

    public async Task<BannerDto?> UpdateAsync(int id, BannerInputDto input)
    {
        Banner? banner = await _bannerRepository.GetByIdAsync(id);
        if (banner == null)
            return null;

        (string cleanImageUrl, string actionType, int? targetId) = await ValidateInputAsync(input);

        banner.Title = input.Title.Trim();
        banner.Subtitle = string.IsNullOrWhiteSpace(input.Subtitle) ? null : input.Subtitle.Trim();
        banner.ImageUrl = cleanImageUrl;
        banner.ActionType = actionType;
        banner.TargetId = targetId;
        banner.SortOrder = input.SortOrder;
        banner.IsActive = input.IsActive;

        await _bannerRepository.SaveChangesAsync();
        return BannerDto.From(banner);
    }

    public async Task<BannerDto?> UpdateVisibilityAsync(int id, bool isActive)
    {
        Banner? banner = await _bannerRepository.GetByIdAsync(id);
        if (banner == null)
            return null;

        banner.IsActive = isActive;
        await _bannerRepository.SaveChangesAsync();
        return BannerDto.From(banner);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Banner? banner = await _bannerRepository.GetByIdAsync(id);
        if (banner == null)
            return false;

        await _bannerRepository.DeleteAsync(banner);
        return true;
    }

    private async Task<(string ImageUrl, string ActionType, int? TargetId)> ValidateInputAsync(BannerInputDto input)
    {
        string? imageUrl = _validationService.CleanImageUrl(input.ImageUrl);
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Please choose a banner image.");

        string actionType = string.IsNullOrWhiteSpace(input.ActionType)
            ? BannerActionTypes.None
            : input.ActionType.Trim();

        if (!BannerActionTypes.IsValid(actionType))
            throw new ArgumentException("ActionType must be None, Category, or Product.");

        if (actionType == BannerActionTypes.None)
            return (imageUrl, actionType, null);

        if (!input.TargetId.HasValue || input.TargetId.Value <= 0)
            throw new ArgumentException($"Please select a valid {actionType.ToLowerInvariant()} target.");

        if (actionType == BannerActionTypes.Category)
        {
            Category? category = await _categoryRepository.GetByIdAsync(input.TargetId.Value);
            if (category == null)
                throw new ArgumentException("The selected category does not exist.");
        }
        else if (actionType == BannerActionTypes.Product)
        {
            Product? product = await _productRepository.GetByIdAsync(input.TargetId.Value);
            if (product == null)
                throw new ArgumentException("The selected product does not exist.");
        }

        return (imageUrl, actionType, input.TargetId.Value);
    }
}
